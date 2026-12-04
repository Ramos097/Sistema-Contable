using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Contable.Models.Entities
{
    [Table("configuracion_correo")]
    public class ConfiguracionCorreo
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Column("empresa_id")]
        public Guid EmpresaId { get; set; }

        [Column("servidor_imap")]
        [MaxLength(200)]
        public string ServidorImap { get; set; } = string.Empty;

        [Column("puerto")]
        public int Puerto { get; set; } = 993;

        [Column("usar_ssl")]
        public bool UsarSsl { get; set; } = true;

        [Column("email_cuenta")]
        [MaxLength(150)]
        public string EmailCuenta { get; set; } = string.Empty;

        [Column("password_cifrado")]
        public string PasswordCifrado { get; set; } = string.Empty;

        [Column("carpeta")]
        [MaxLength(100)]
        public string Carpeta { get; set; } = "INBOX";

        [Column("filtro_asunto")]
        [MaxLength(200)]
        public string FiltroAsunto { get; set; } = "Factura";

        [Column("solo_no_leidos")]
        public bool SoloNoLeidos { get; set; } = true;

        [Column("intervalo_minutos")]
        public int IntervaloMinutos { get; set; } = 60;

        [Column("activo")]
        public bool Activo { get; set; } = true;

        [Column("ultima_sincronizacion")]
        public DateTime? UltimaSincronizacion { get; set; }

        [Column("creado_en")]
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

        [Column("actualizado_en")]
        public DateTime ActualizadoEn { get; set; } = DateTime.UtcNow;

        [ForeignKey("EmpresaId")]
        public Empresa? Empresa { get; set; }
    }
}