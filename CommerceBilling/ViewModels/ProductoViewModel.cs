using System.ComponentModel.DataAnnotations;

namespace CommerceBilling.ViewModels
{
    public class ProductoViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal PrecioUnitario { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int StockDisponible { get; set; }

        [Required(ErrorMessage = "El IVA es obligatorio.")]
        [Range(0, double.MaxValue, ErrorMessage = "El IVA no puede ser negativo.")]
        public decimal Iva { get; set; }
    }
}