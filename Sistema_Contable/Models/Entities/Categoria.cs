using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Contable.Models.Entities
{
    [Table("categorias")]
    public class Categoria
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Column("empresa_id")]
        public Guid? EmpresaId { get; set; }

        [Column("nombre")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Column("tipo")]
        [MaxLength(20)]
        public string Tipo { get; set; } = string.Empty;

        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Column("color")]
        [MaxLength(7)]
        public string Color { get; set; } = "#3B82F6";

        [Column("padre_id")]
        public Guid? PadreId { get; set; }

        [Column("codigo_contable")]
        [MaxLength(20)]
        public string? CodigoContable { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;

        [Column("orden")]
        public int Orden { get; set; } = 0;

        [Column("creado_en")]
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

        [Column("actualizado_en")]
        public DateTime ActualizadoEn { get; set; } = DateTime.UtcNow;

        [ForeignKey("EmpresaId")]
        public Empresa? Empresa { get; set; }

        [ForeignKey("PadreId")]
        public Categoria? Padre { get; set; }

        public ICollection<Categoria> SubCategorias { get; set; } = new List<Categoria>();
        public ICollection<Factura> Facturas { get; set; } = new List<Factura>();
    }
}