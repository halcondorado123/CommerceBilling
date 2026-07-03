using CommerceBilling.Domain.Common;

namespace CommerceBilling.Domain.Entities
{
    public class LineaFactura : BaseEntity
    {
        public int FacturaId { get; set; }
        public Factura? Factura { get; set; }
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Iva { get; set; }
        public decimal Subtotal { get; set; }
        public decimal ValorIva { get; set; }
        public decimal TotalLinea { get; set; }
        public string DescripcionProducto { get; set; } = string.Empty;
    }
}
