using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Sistema_Contable.Data;
using Sistema_Contable.Models.Entities;

namespace Sistema_Contable.Services
{
    public class FacturaXmlService : IFacturaXmlService
    {
        private readonly AppDbContext _context;

        public FacturaXmlService(AppDbContext context)
        {
            _context = context;
        }

        // Helper: parsear decimales con formato XML (punto como separador)
        private static decimal ParseDecimal(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return 0;
            decimal.TryParse(valor, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result);
            return result;
        }

        // Helper: parsear fechas del XML y convertirlas a UTC (CRUCIAL para PostgreSQL)
        // El XML de Hacienda viene con zona horaria: 2026-11-19T21:19:38-06:00
        private static DateTime ParseFechaUtc(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return DateTime.UtcNow;

            // DateTimeOffset maneja correctamente la zona horaria (-06:00)
            if (DateTimeOffset.TryParse(valor, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTimeOffset dto))
            {
                return dto.UtcDateTime; // Convertir a UTC para PostgreSQL
            }

            if (DateTime.TryParse(valor, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime dt))
            {
                return dt.Kind == DateTimeKind.Unspecified
                    ? DateTime.SpecifyKind(dt, DateTimeKind.Utc)
                    : dt.ToUniversalTime();
            }

            return DateTime.UtcNow;
        }

        public async Task<Factura> ParsearXmlAsync(byte[] contenidoXml, Guid empresaId)
        {
            var xmlString = System.Text.Encoding.UTF8.GetString(contenidoXml);
            var doc = XDocument.Parse(xmlString);

            XNamespace ns = "https://cdn.comprobanteselectronicos.go.cr/xml-schemas/v4.4/facturaElectronica";

            var factura = new Factura
            {
                EmpresaId = empresaId,
                ClaveNumerica = doc.Root?.Element(ns + "Clave")?.Value,
                NumeroConsecutivo = doc.Root?.Element(ns + "NumeroConsecutivo")?.Value,
                TipoComprobante = "FacturaElectronica",
                FechaEmision = ParseFechaUtc(doc.Root?.Element(ns + "FechaEmision")?.Value),
                ProveedorSistemas = doc.Root?.Element(ns + "ProveedorSistemas")?.Value,
                XmlCompleto = xmlString,
                Origen = "correo"
            };

            // --- EMISOR ---
            var emisor = doc.Root?.Element(ns + "Emisor");
            if (emisor != null)
            {
                factura.EmisorNombre = emisor.Element(ns + "Nombre")?.Value;
                factura.EmisorNombreComercial = emisor.Element(ns + "NombreComercial")?.Value;

                var identificacion = emisor.Element(ns + "Identificacion");
                if (identificacion != null)
                {
                    factura.EmisorTipoId = identificacion.Element(ns + "Tipo")?.Value;
                    factura.EmisorNumeroId = identificacion.Element(ns + "Numero")?.Value;
                }

                var ubicacion = emisor.Element(ns + "Ubicacion");
                if (ubicacion != null)
                {
                    factura.EmisorProvincia = ubicacion.Element(ns + "Provincia")?.Value;
                    factura.EmisorCanton = ubicacion.Element(ns + "Canton")?.Value;
                    factura.EmisorDistrito = ubicacion.Element(ns + "Distrito")?.Value;
                    factura.EmisorDireccion = ubicacion.Element(ns + "OtrasSenas")?.Value;
                }

                var telefono = emisor.Element(ns + "Telefono");
                if (telefono != null)
                    factura.EmisorTelefono = telefono.Element(ns + "NumTelefono")?.Value;

                factura.EmisorEmail = emisor.Element(ns + "CorreoElectronico")?.Value;
                factura.EmisorCodigoActividad = doc.Root?.Element(ns + "CodigoActividadEmisor")?.Value;
            }

            // --- RECEPTOR ---
            var receptor = doc.Root?.Element(ns + "Receptor");
            if (receptor != null)
            {
                factura.ReceptorNombre = receptor.Element(ns + "Nombre")?.Value;

                var identificacion = receptor.Element(ns + "Identificacion");
                if (identificacion != null)
                {
                    factura.ReceptorTipoId = identificacion.Element(ns + "Tipo")?.Value;
                    factura.ReceptorNumeroId = identificacion.Element(ns + "Numero")?.Value;
                }

                var ubicacion = receptor.Element(ns + "Ubicacion");
                if (ubicacion != null)
                {
                    factura.ReceptorProvincia = ubicacion.Element(ns + "Provincia")?.Value;
                    factura.ReceptorCanton = ubicacion.Element(ns + "Canton")?.Value;
                    factura.ReceptorDistrito = ubicacion.Element(ns + "Distrito")?.Value;
                    factura.ReceptorDireccion = ubicacion.Element(ns + "OtrasSenas")?.Value;
                }

                var telefono = receptor.Element(ns + "Telefono");
                if (telefono != null)
                    factura.ReceptorTelefono = telefono.Element(ns + "NumTelefono")?.Value;

                factura.ReceptorEmail = receptor.Element(ns + "CorreoElectronico")?.Value;
            }

            // --- CONDICIONES DE VENTA ---
            factura.CondicionVenta = doc.Root?.Element(ns + "CondicionVenta")?.Value;
            int.TryParse(doc.Root?.Element(ns + "PlazoCredito")?.Value, out int plazo);
            factura.PlazoCredito = plazo;

            // --- DETALLE SERVICIO ---
            var detalleServicio = doc.Root?.Element(ns + "DetalleServicio");
            if (detalleServicio != null)
            {
                foreach (var linea in detalleServicio.Elements(ns + "LineaDetalle"))
                {
                    var detalle = new DetalleFactura
                    {
                        FacturaId = factura.Id,
                        NumeroLinea = int.Parse(linea.Element(ns + "NumeroLinea")?.Value ?? "0"),
                        CodigoCabys = linea.Element(ns + "CodigoCABYS")?.Value,
                        Descripcion = linea.Element(ns + "Detalle")?.Value ?? string.Empty,
                        Cantidad = ParseDecimal(linea.Element(ns + "Cantidad")?.Value),
                        UnidadMedida = linea.Element(ns + "UnidadMedida")?.Value,
                        PrecioUnitario = ParseDecimal(linea.Element(ns + "PrecioUnitario")?.Value),
                        MontoTotal = ParseDecimal(linea.Element(ns + "MontoTotal")?.Value),
                        Subtotal = ParseDecimal(linea.Element(ns + "SubTotal")?.Value),
                        BaseImponible = ParseDecimal(linea.Element(ns + "BaseImponible")?.Value),
                        MontoTotalLinea = ParseDecimal(linea.Element(ns + "MontoTotalLinea")?.Value)
                    };

                    var impuesto = linea.Element(ns + "Impuesto");
                    if (impuesto != null)
                    {
                        detalle.ImpuestoCodigo = impuesto.Element(ns + "Codigo")?.Value;
                        detalle.ImpuestoCodigoTarifa = impuesto.Element(ns + "CodigoTarifaIVA")?.Value;
                        detalle.ImpuestoTarifa = ParseDecimal(impuesto.Element(ns + "Tarifa")?.Value);
                        detalle.ImpuestoMonto = ParseDecimal(impuesto.Element(ns + "Monto")?.Value);
                    }

                    detalle.ImpuestoAsumidoEmisor = ParseDecimal(linea.Element(ns + "ImpuestoAsumidoEmisorFabrica")?.Value);
                    detalle.ImpuestoNeto = ParseDecimal(linea.Element(ns + "ImpuestoNeto")?.Value);

                    factura.Detalles.Add(detalle);
                }
            }

            // --- RESUMEN FACTURA ---
            var resumen = doc.Root?.Element(ns + "ResumenFactura");
            if (resumen != null)
            {
                var moneda = resumen.Element(ns + "CodigoTipoMoneda");
                if (moneda != null)
                {
                    factura.CodigoMoneda = moneda.Element(ns + "CodigoMoneda")?.Value ?? "CRC";
                    factura.TipoCambio = ParseDecimal(moneda.Element(ns + "TipoCambio")?.Value);
                }

                factura.TotalServiciosGravados = ParseDecimal(resumen.Element(ns + "TotalServGravados")?.Value);
                factura.TotalServiciosExentos = ParseDecimal(resumen.Element(ns + "TotalServExentos")?.Value);
                factura.TotalServiciosExonerado = ParseDecimal(resumen.Element(ns + "TotalServExonerado")?.Value);

                factura.TotalMercanciasGravadas = ParseDecimal(resumen.Element(ns + "TotalMercanciasGravadas")?.Value);
                factura.TotalMercanciasExentas = ParseDecimal(resumen.Element(ns + "TotalMercanciasExentas")?.Value);
                factura.TotalMercExonerada = ParseDecimal(resumen.Element(ns + "TotalMercExonerada")?.Value);

                factura.TotalGravado = ParseDecimal(resumen.Element(ns + "TotalGravado")?.Value);
                factura.TotalExento = ParseDecimal(resumen.Element(ns + "TotalExento")?.Value);
                factura.TotalExonerado = ParseDecimal(resumen.Element(ns + "TotalExonerado")?.Value);
                factura.TotalNoSujeto = ParseDecimal(resumen.Element(ns + "TotalNoSujeto")?.Value);

                factura.TotalVenta = ParseDecimal(resumen.Element(ns + "TotalVenta")?.Value);
                factura.TotalDescuentos = ParseDecimal(resumen.Element(ns + "TotalDescuentos")?.Value);
                factura.TotalVentaNeta = ParseDecimal(resumen.Element(ns + "TotalVentaNeta")?.Value);

                factura.TotalImpuesto = ParseDecimal(resumen.Element(ns + "TotalImpuesto")?.Value);
                factura.TotalOtrosCargos = ParseDecimal(resumen.Element(ns + "TotalOtrosCargos")?.Value);
                factura.TotalComprobante = ParseDecimal(resumen.Element(ns + "TotalComprobante")?.Value);

                // Medio de pago
                var medioPago = resumen.Element(ns + "MedioPago");
                if (medioPago != null)
                {
                    factura.MedioPago = medioPago.Element(ns + "TipoMedioPago")?.Value;
                    decimal.TryParse(
                        medioPago.Element(ns + "TotalMedioPago")?.Value,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out decimal totalMedio);

                    factura.MediosPago.Add(new FacturaMedioPago
                    {
                        TipoMedioPago = medioPago.Element(ns + "TipoMedioPago")?.Value ?? string.Empty,
                        TotalMedioPago = totalMedio
                    });
                }
            }

            // --- OTROS ---
            var otros = doc.Root?.Element(ns + "Otros");
            if (otros != null)
            {
                factura.OtrosContenido = otros.Element(ns + "OtroContenido")?.Value;
            }

            return factura;
        }

        public async Task<int> ProcesarCorreoAsync(CorreoFactura correo, Guid empresaId)
        {
            int facturasProcesadas = 0;
            int facturasIgnoradas = 0;

            Console.WriteLine($"Procesando correo: {correo.Asunto}");
            Console.WriteLine($"Adjuntos encontrados: {correo.Adjuntos.Count}");

            foreach (var adjunto in correo.Adjuntos)
            {
                Console.WriteLine($"Archivo: {adjunto.NombreArchivo} ({adjunto.Contenido.Length} bytes)");

                try
                {
                    var factura = await ParsearXmlAsync(adjunto.Contenido, empresaId);
                    factura.EmailOrigen = correo.De;
                    factura.FechaRecepcion = DateTime.UtcNow;
                    factura.Estado = "pendiente";
                    factura.MesCierre = factura.FechaEmision.ToString("yyyy-MM");

                    // VERIFICAR si ya existe una factura con esa clave numerica
                    if (!string.IsNullOrEmpty(factura.ClaveNumerica))
                    {
                        var yaExiste = await _context.Facturas
                            .AnyAsync(f => f.ClaveNumerica == factura.ClaveNumerica);

                        if (yaExiste)
                        {
                            Console.WriteLine($"  [DUPLICADA] Factura ya existe: {factura.ClaveNumerica}");
                            facturasIgnoradas++;
                            continue;
                        }
                    }

                    _context.Facturas.Add(factura);
                    facturasProcesadas++;
                    Console.WriteLine($"Factura procesada: {factura.ClaveNumerica}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ERROR procesando {adjunto.NombreArchivo}: {ex.Message}");
                    Console.WriteLine($"Detalle: {ex.StackTrace}");
                }
            }

            // Solo guardar si hay facturas nuevas
            if (facturasProcesadas > 0)
            {
                await _context.SaveChangesAsync();
            }

            Console.WriteLine($"Total: {facturasProcesadas} nuevas, {facturasIgnoradas} duplicadas");
            return facturasProcesadas;
        }
    }
}