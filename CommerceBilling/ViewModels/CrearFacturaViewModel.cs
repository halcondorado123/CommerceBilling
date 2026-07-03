using System.ComponentModel.DataAnnotations;

namespace CommerceBilling.ViewModels
{
    public class CrearFacturaViewModel
    {
        [Required]
        public int ClienteId { get; set; }

        public List<LineaFacturaViewModel> Lineas { get; set; } = new();
    }
}
