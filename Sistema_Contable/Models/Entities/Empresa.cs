using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Contable.Models.Entities
{
    [Table("empresas")]
    public class Empresa
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Column("nombre")]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Column("nombre_comercial")]
        [MaxLength(150)]
        public string? NombreComercial { get; set; }

        [Column("tipo_identificacion")]
        [MaxLength(2)]
        public string TipoIdentificacion { get; set; } = "02";

        [Column("numero_identificacion")]
        [MaxLength(20)]
        public string? NumeroIdentificacion { get; set; }

        [Column("email")]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Column("telefono_codigo_pais")]
        [MaxLength(5)]
        public string TelefonoCodigoPais { get; set; } = "506";

        [Column("telefono_numero")]
        [MaxLength(20)]
        public string? TelefonoNumero { get; set; }

        [Column("correo_electronico")]
        [MaxLength(150)]
        public string? CorreoElectronico { get; set; }

        [Column("provincia")]
        [MaxLength(2)]
        public string? Provincia { get; set; }

        [Column("canton")]
        [MaxLength(2)]
        public string? Canton { get; set; }

        [Column("distrito")]
        [MaxLength(2)]
        public string? Distrito { get; set; }

        [Column("barrio")]
        [MaxLength(100)]
        public string? Barrio { get; set; }

        [Column("otras_senas")]
        public string? OtrasSenas { get; set; }

        [Column("codigo_actividad")]
        [MaxLength(10)]
        public string? CodigoActividad { get; set; }

        [Column("plan")]
        [MaxLength(20)]
        public string Plan { get; set; } = "basico";

        [Column("moneda_default")]
        [MaxLength(3)]
        public string MonedaDefault { get; set; } = "CRC";

        [Column("activo")]
        public bool Activo { get; set; } = true;

        [Column("creado_en")]
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

        [Column("actualizado_en")]
        public DateTime ActualizadoEn { get; set; } = DateTime.UtcNow;

        // Relaciones
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
        public ICollection<Factura> Facturas { get; set; } = new List<Factura>();
        public ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();
    }
}