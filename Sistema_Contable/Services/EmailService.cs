using MailKit.Net.Imap;
using MailKit.Search;
using MimeKit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sistema_Contable.Services
{
    public class EmailService : IEmailService
    {
        public async Task<List<CorreoFactura>> ObtenerCorreosConFacturasAsync(
            string servidorImap,
            int puerto,
            bool usarSsl,
            string email,
            string password,
            string carpeta = "INBOX",
            string filtroAsunto = "Factura",
            bool soloNoLeidos = true)
        {
            var correos = new List<CorreoFactura>();

            using var client = new ImapClient();
            await client.ConnectAsync(servidorImap, puerto, usarSsl);
            await client.AuthenticateAsync(email, password);

            var inbox = await client.GetFolderAsync(carpeta);
            await inbox.OpenAsync(MailKit.FolderAccess.ReadOnly);

            // Buscar correos
            SearchQuery query = SearchQuery.SubjectContains(filtroAsunto);
            if (soloNoLeidos)
                query = SearchQuery.And(query, SearchQuery.NotSeen);

            var uids = await inbox.SearchAsync(query);

            foreach (var uid in uids)
            {
                var message = await inbox.GetMessageAsync(uid);
                var correo = new CorreoFactura
                {
                    Asunto = message.Subject ?? string.Empty,
                    De = message.From.ToString(),
                    Fecha = message.Date.LocalDateTime,
                    Cuerpo = message.TextBody ?? message.HtmlBody ?? string.Empty
                };

                // Extraer adjuntos XML
                foreach (var attachment in message.Attachments)
                {
                    if (attachment is MimePart mimePart &&
                        mimePart.FileName?.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        using var memoryStream = new MemoryStream();
                        await mimePart.Content!.DecodeToAsync(memoryStream);

                        correo.Adjuntos.Add(new AdjuntoFactura
                        {
                            NombreArchivo = mimePart.FileName,
                            Contenido = memoryStream.ToArray(),
                            TipoContenido = mimePart.ContentType.MimeType
                        });
                    }
                }

                if (correo.Adjuntos.Count > 0)
                    correos.Add(correo);
            }

            await client.DisconnectAsync(true);
            return correos;
        }
    }
}