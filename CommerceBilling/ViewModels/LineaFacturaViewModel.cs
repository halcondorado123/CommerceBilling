using System.ComponentModel.DataAnnotations;

namespace CommerceBilling.ViewModels
{
    public class LineaFacturaViewModel
    {
        [Required]
        public int ProductoId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
    }
}
