using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Contable.Models.Entities
{
    [Table("detalle_factura")]
    public class DetalleFactura
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        [Column("factura_id")]
        public Guid FacturaId { get; set; }

        [Column("numero_linea")]
        public int NumeroLinea { get; set; }

        [Column("codigo_cabys")]
        [MaxLength(13)]
        public string? CodigoCabys { get; set; }

        [Column("descripcion")]
        [MaxLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [Column("cantidad")]
        public decimal Cantidad { get; set; } = 1;

        [Column("unidad_medida")]
        [MaxLength(10)]
        public string? UnidadMedida { get; set; }

        [Column("precio_unitario")]
        public decimal PrecioUnitario { get; set; }

        [Column("monto_total")]
        public decimal MontoTotal { get; set; }

        [Column("subtotal")]
        public decimal Subtotal { get; set; }

        [Column("base_imponible")]
        public decimal BaseImponible { get; set; } = 0;

        [Column("monto_descuento")]
        public decimal MontoDescuento { get; set; } = 0;

        [Column("naturaleza_descuento")]
        [MaxLength(200)]
        public string? NaturalezaDescuento { get; set; }

        [Column("impuesto_codigo")]
        [MaxLength(2)]
        public string? ImpuestoCodigo { get; set; }

        [Column("impuesto_tarifa")]
        public decimal ImpuestoTarifa { get; set; } = 0;

        [Column("impuesto_monto")]
        public decimal ImpuestoMonto { get; set; } = 0;

        [Column("impuesto_codigo_tarifa")]
        [MaxLength(2)]
        public string? ImpuestoCodigoTarifa { get; set; }

        [Column("impuesto_exento")]
        public bool ImpuestoExento { get; set; } = false;

        [Column("impuesto_asumido_emisor")]
        public decimal ImpuestoAsumidoEmisor { get; set; } = 0;

        [Column("impuesto_neto")]
        public decimal ImpuestoNeto { get; set; } = 0;

        [Column("monto_total_linea")]
        public decimal MontoTotalLinea { get; set; }

        [Column("orden")]
        public int Orden { get; set; } = 0;

        [ForeignKey("FacturaId")]
        public Factura? Factura { get; set; }
    }
}