using CommerceBilling.Application.Interfaces;
using CommerceBilling.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CommerceBilling.Pages.Facturas
{
    public class IndexModel : PageModel
    {
        private readonly IFacturaService _facturaService;

        public IndexModel(IFacturaService facturaService)
        {
            _facturaService = facturaService;
        }

        public List<FacturaListViewModel> Facturas { get; set; } = new();

        public async Task OnGetAsync()
        {
            var facturas = await _facturaService.ObtenerFacturasAsync();

            Facturas = facturas.Select(f => new FacturaListViewModel
            {
                Id = f.Id,
                FechaEmision = f.FechaEmision,
                Cliente = f.Cliente?.NombreRazonSocial ?? string.Empty,
                TotalGeneral = f.TotalGeneral,
                Estado = f.Estado.ToString()
            }).ToList();
        }
    }
}
