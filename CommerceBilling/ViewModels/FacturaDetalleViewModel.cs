namespace CommerceBilling.ViewModels
{
    public class FacturaDetalleViewModel
    {
        public int Id { get; set; }
        public DateTime FechaEmision { get; set; }

        public string Cliente { get; set; } = string.Empty;
        public string Nit { get; set; } = string.Empty;

        public decimal Subtotal { get; set; }
        public decimal TotalImpuestos { get; set; }
        public decimal TotalGeneral { get; set; }

        public string Estado { get; set; } = string.Empty;

        public List<FacturaLineaDetalleViewModel> Lineas { get; set; } = new();
    }
}
