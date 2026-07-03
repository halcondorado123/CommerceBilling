namespace CommerceBilling.ViewModels
{
    public class FacturaListViewModel
    {
        public int Id { get; set; }
        public DateTime FechaEmision { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public decimal TotalGeneral { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
