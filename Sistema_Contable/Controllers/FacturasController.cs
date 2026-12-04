using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema_Contable.Data;
using Sistema_Contable.Models.Entities;
using Sistema_Contable.Services;

namespace Sistema_Contable.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacturasController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IFacturaXmlService _facturaXmlService;

        public FacturasController(
            AppDbContext context,
            IEmailService emailService,
            IFacturaXmlService facturaXmlService)
        {
            _context = context;
            _emailService = emailService;
            _facturaXmlService = facturaXmlService;
        }

        // GET: api/facturas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Factura>>> GetFacturas()
        {
            return await _context.Facturas
                .Include(f => f.Detalles)
                .Include(f => f.MediosPago)
                .OrderByDescending(f => f.FechaEmision)
                .ToListAsync();
        }

        // GET: api/facturas/pendientes
        [HttpGet("pendientes")]
        public async Task<ActionResult<IEnumerable<Factura>>> GetFacturasPendientes()
        {
            return await _context.Facturas
                .Where(f => f.Estado == "pendiente")
                .OrderByDescending(f => f.FechaEmision)
                .ToListAsync();
        }

        // GET: api/facturas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Factura>> GetFactura(Guid id)
        {
            var factura = await _context.Facturas
                .Include(f => f.Detalles)
                .Include(f => f.MediosPago)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (factura == null)
            {
                return NotFound(new { mensaje = "Factura no encontrada" });
            }

            return factura;
        }

        // POST: api/facturas/sincronizar
        [HttpPost("sincronizar")]
        public async Task<IActionResult> SincronizarFacturas([FromBody] SincronizarRequest request)
        {
            try
            {
                var config = await _context.ConfiguracionesCorreo
                    .FirstOrDefaultAsync(c => c.EmpresaId == request.EmpresaId && c.Activo);

                if (config == null)
                    return BadRequest(new { mensaje = "No hay configuración de correo para esta empresa" });

                var correos = await _emailService.ObtenerCorreosConFacturasAsync(
                    config.ServidorImap,
                    config.Puerto,
                    config.UsarSsl,
                    config.EmailCuenta,
                    config.PasswordCifrado,
                    config.Carpeta,
                    config.FiltroAsunto,
                    config.SoloNoLeidos
                );

                int totalFacturas = 0;
                foreach (var correo in correos)
                {
                    totalFacturas += await _facturaXmlService.ProcesarCorreoAsync(correo, request.EmpresaId);
                }

                config.UltimaSincronizacion = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    mensaje = "✅ Sincronización completada",
                    correosRevisados = correos.Count,
                    facturasProcesadas = totalFacturas
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = "❌ Error al sincronizar",
                    error = ex.Message
                });
            }
        }

        // PUT: api/facturas/5/clasificar
        [HttpPut("{id}/clasificar")]
        public async Task<IActionResult> ClasificarFactura(Guid id, [FromBody] ClasificarRequest request)
        {
            var factura = await _context.Facturas.FindAsync(id);
            if (factura == null)
                return NotFound(new { mensaje = "Factura no encontrada" });

            factura.CategoriaId = request.CategoriaId;
            factura.Estado = "clasificada";
            factura.Observaciones = request.Observaciones;
            factura.ActualizadoEn = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "✅ Factura clasificada correctamente" });
        }

        // DELETE: api/facturas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFactura(Guid id)
        {
            var factura = await _context.Facturas.FindAsync(id);
            if (factura == null)
                return NotFound(new { mensaje = "Factura no encontrada" });

            factura.Estado = "descartada";
            factura.ActualizadoEn = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "✅ Factura descartada" });
        }
    }

    // DTOs para las peticiones
    public class SincronizarRequest
    {
        public Guid EmpresaId { get; set; }
    }

    public class ClasificarRequest
    {
        public Guid CategoriaId { get; set; }
        public string? Observaciones { get; set; }
    }
}
