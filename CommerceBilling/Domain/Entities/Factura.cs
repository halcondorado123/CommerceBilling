using CommerceBilling.Domain.Common;
using CommerceBilling.Domain.Enums;

namespace CommerceBilling.Domain.Entities
{
    public class Factura : BaseEntity
    {
        public DateTime FechaEmision { get; set; } = DateTime.UtcNow;
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TotalImpuestos { get; set; }
        public decimal TotalGeneral { get; set; }
        public BillStatus Estado { get; set; } = BillStatus.Activa;
        public List<LineaFactura> Lineas { get; set; } = new();
    }
}
