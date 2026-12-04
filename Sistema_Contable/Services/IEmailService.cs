using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sistema_Contable.Services
{
    public interface IEmailService
    {
        Task<List<CorreoFactura>> ObtenerCorreosConFacturasAsync(
            string servidorImap,
            int puerto,
            bool usarSsl,
            string email,
            string password,
            string carpeta = "INBOX",
            string filtroAsunto = "Factura",
            bool soloNoLeidos = true
        );
    }

    public class CorreoFactura
    {
        public string Asunto { get; set; } = string.Empty;
        public string De { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Cuerpo { get; set; } = string.Empty;
        public List<AdjuntoFactura> Adjuntos { get; set; } = new();
    }

    public class AdjuntoFactura
    {
        public string NombreArchivo { get; set; } = string.Empty;
        public byte[] Contenido { get; set; } = Array.Empty<byte>();
        public string TipoContenido { get; set; } = string.Empty;
    }
}