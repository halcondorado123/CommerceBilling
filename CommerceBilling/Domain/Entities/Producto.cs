using CommerceBilling.Domain.Common;

namespace CommerceBilling.Domain.Entities
{
    public class Producto : BaseEntity
    {
        public string Codigo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public int StockDisponible { get; set; }
        public decimal Iva { get; set; }
    }
}
