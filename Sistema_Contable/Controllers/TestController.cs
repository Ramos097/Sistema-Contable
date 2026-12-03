using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema_Contable.Data;

namespace Sistema_Contable.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TestController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("conexion")]
        public async Task<IActionResult> ProbarConexion()
        {
            try
            {
                var puedeConectar = await _context.Database.CanConnectAsync();
                return Ok(new
                {
                    mensaje = "✅ Conexión exitosa a PostgreSQL",
                    conectado = puedeConectar
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = "❌ Error de conexión",
                    error = ex.Message
                });
            }
        }
    }
}
