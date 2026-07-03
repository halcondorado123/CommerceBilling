namespace CommerceBilling.Application.DTOs
{
    public class ProductoDto
    {
        public string Codigo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public int StockDisponible { get; set; }
        public decimal Iva { get; set; }
    }
}
