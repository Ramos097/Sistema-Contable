using Sistema_Contable.Models.Entities;
using System.Threading.Tasks;

namespace Sistema_Contable.Services
{
    public interface IFacturaXmlService
    {
        Task<Factura> ParsearXmlAsync(byte[] contenidoXml, Guid empresaId);
        Task<int> ProcesarCorreoAsync(CorreoFactura correo, Guid empresaId);
    }
}