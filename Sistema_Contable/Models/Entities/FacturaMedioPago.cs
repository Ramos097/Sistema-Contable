using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Contable.Models.Entities
{
    [Table("factura_medios_pago")]
    public class FacturaMedioPago
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Column("factura_id")]
        public Guid FacturaId { get; set; }

        [Column("tipo_medio_pago")]
        [MaxLength(2)]
        public string TipoMedioPago { get; set; } = string.Empty;

        [Column("total_medio_pago")]
        public decimal TotalMedioPago { get; set; }

        [Column("orden")]
        public int Orden { get; set; } = 0;

        [ForeignKey("FacturaId")]
        public Factura? Factura { get; set; }
    }
}