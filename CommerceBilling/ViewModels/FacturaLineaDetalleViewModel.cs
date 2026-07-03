namespace CommerceBilling.ViewModels
{
    public class FacturaLineaDetalleViewModel
    {
        public string Producto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Iva { get; set; }
        public decimal Subtotal { get; set; }
        public decimal ValorIva { get; set; }
        public decimal TotalLinea { get; set; }
    }
}
