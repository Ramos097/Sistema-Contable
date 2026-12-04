using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Contable.Models.Entities
{
    [Table("facturas")]
    public class Factura
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Column("empresa_id")]
        public Guid EmpresaId { get; set; }

        [Column("categoria_id")]
        public Guid? CategoriaId { get; set; }

        [Column("clave_numerica")]
        [MaxLength(50)]
        public string? ClaveNumerica { get; set; }

        [Column("numero_consecutivo")]
        [MaxLength(20)]
        public string? NumeroConsecutivo { get; set; }

        [Column("tipo_comprobante")]
        [MaxLength(30)]
        public string TipoComprobante { get; set; } = "FacturaElectronica";

        [Column("fecha_emision")]
        public DateTime FechaEmision { get; set; }

        [Column("fecha_recepcion")]
        public DateTime FechaRecepcion { get; set; } = DateTime.UtcNow;

        // EMISOR
        [Column("emisor_nombre")]
        [MaxLength(200)]
        public string? EmisorNombre { get; set; }

        [Column("emisor_nombre_comercial")]
        [MaxLength(200)]
        public string? EmisorNombreComercial { get; set; }

        [Column("emisor_tipo_id")]
        [MaxLength(2)]
        public string? EmisorTipoId { get; set; }

        [Column("emisor_numero_id")]
        [MaxLength(20)]
        public string? EmisorNumeroId { get; set; }

        [Column("emisor_email")]
        [MaxLength(150)]
        public string? EmisorEmail { get; set; }

        [Column("emisor_telefono")]
        [MaxLength(30)]
        public string? EmisorTelefono { get; set; }

        [Column("emisor_provincia")]
        [MaxLength(2)]
        public string? EmisorProvincia { get; set; }

        [Column("emisor_canton")]
        [MaxLength(2)]
        public string? EmisorCanton { get; set; }

        [Column("emisor_distrito")]
        [MaxLength(2)]
        public string? EmisorDistrito { get; set; }

        [Column("emisor_direccion")]
        public string? EmisorDireccion { get; set; }

        [Column("emisor_codigo_actividad")]
        [MaxLength(10)]
        public string? EmisorCodigoActividad { get; set; }

        // RECEPTOR
        [Column("receptor_nombre")]
        [MaxLength(200)]
        public string? ReceptorNombre { get; set; }

        [Column("receptor_tipo_id")]
        [MaxLength(2)]
        public string? ReceptorTipoId { get; set; }

        [Column("receptor_numero_id")]
        [MaxLength(20)]
        public string? ReceptorNumeroId { get; set; }

        [Column("receptor_email")]
        [MaxLength(150)]
        public string? ReceptorEmail { get; set; }

        [Column("receptor_telefono")]
        [MaxLength(30)]
        public string? ReceptorTelefono { get; set; }

        [Column("receptor_provincia")]
        [MaxLength(2)]
        public string? ReceptorProvincia { get; set; }

        [Column("receptor_canton")]
        [MaxLength(2)]
        public string? ReceptorCanton { get; set; }

        [Column("receptor_distrito")]
        [MaxLength(2)]
        public string? ReceptorDistrito { get; set; }

        [Column("receptor_direccion")]
        public string? ReceptorDireccion { get; set; }

        // Condiciones
        [Column("condicion_venta")]
        [MaxLength(2)]
        public string? CondicionVenta { get; set; }

        [Column("plazo_credito")]
        public int PlazoCredito { get; set; } = 0;

        [Column("medio_pago")]
        [MaxLength(2)]
        public string? MedioPago { get; set; }

        // Moneda
        [Column("codigo_moneda")]
        [MaxLength(3)]
        public string CodigoMoneda { get; set; } = "CRC";

        [Column("tipo_cambio")]
        public decimal TipoCambio { get; set; } = 1.0m;

        // Montos
        [Column("total_mercancias_gravadas")]
        public decimal TotalMercanciasGravadas { get; set; } = 0;

        [Column("total_mercancias_exentas")]
        public decimal TotalMercanciasExentas { get; set; } = 0;

        [Column("total_merc_exonerada")]
        public decimal TotalMercExonerada { get; set; } = 0;

        [Column("total_servicios_gravados")]
        public decimal TotalServiciosGravados { get; set; } = 0;

        [Column("total_servicios_exentos")]
        public decimal TotalServiciosExentos { get; set; } = 0;

        [Column("total_servicios_exonerado")]
        public decimal TotalServiciosExonerado { get; set; } = 0;

        [Column("total_gravado")]
        public decimal TotalGravado { get; set; } = 0;

        [Column("total_exento")]
        public decimal TotalExento { get; set; } = 0;

        [Column("total_exonerado")]
        public decimal TotalExonerado { get; set; } = 0;

        [Column("total_no_sujeto")]
        public decimal TotalNoSujeto { get; set; } = 0;

        [Column("total_venta")]
        public decimal TotalVenta { get; set; } = 0;

        [Column("total_descuentos")]
        public decimal TotalDescuentos { get; set; } = 0;

        [Column("total_venta_neta")]
        public decimal TotalVentaNeta { get; set; } = 0;

        [Column("total_impuesto")]
        public decimal TotalImpuesto { get; set; } = 0;

        [Column("total_otros_cargos")]
        public decimal TotalOtrosCargos { get; set; } = 0;

        [Column("total_comprobante")]
        public decimal TotalComprobante { get; set; }

        // Origen
        [Column("origen")]
        [MaxLength(20)]
        public string Origen { get; set; } = "correo";

        [Column("email_origen")]
        [MaxLength(150)]
        public string? EmailOrigen { get; set; }

        [Column("archivo_xml_ruta")]
        public string? ArchivoXmlRuta { get; set; }

        [Column("archivo_pdf_ruta")]
        public string? ArchivoPdfRuta { get; set; }

        [Column("xml_completo")]
        public string? XmlCompleto { get; set; }

        // Estado
        [Column("estado")]
        [MaxLength(20)]
        public string Estado { get; set; } = "pendiente";

        [Column("mes_cierre")]
        [MaxLength(7)]
        public string? MesCierre { get; set; }

        [Column("observaciones")]
        public string? Observaciones { get; set; }

        [Column("otros_contenido")]
        public string? OtrosContenido { get; set; }

        [Column("proveedor_sistemas")]
        [MaxLength(20)]
        public string? ProveedorSistemas { get; set; }

        [Column("creada_por")]
        public Guid? CreadaPor { get; set; }

        [Column("creado_en")]
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

        [Column("actualizado_en")]
        public DateTime ActualizadoEn { get; set; } = DateTime.UtcNow;

        // Relaciones
        [ForeignKey("EmpresaId")]
        public Empresa? Empresa { get; set; }

        [ForeignKey("CategoriaId")]
        public Categoria? Categoria { get; set; }

        public ICollection<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>();
        public ICollection<FacturaMedioPago> MediosPago { get; set; } = new List<FacturaMedioPago>();
    }
}