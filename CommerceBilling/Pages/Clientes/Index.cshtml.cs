using CommerceBilling.Application.Interfaces;
using CommerceBilling.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CommerceBilling.Pages.Clientes
{
    public class IndexModel : PageModel
    {
        private readonly IClienteService _clienteService;

        public IndexModel(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [BindProperty(SupportsGet = true)]
        public string? Nit { get; set; }

        public List<ClienteListViewModel> Clientes { get; set; } = new();

        public async Task OnGetAsync()
        {
            var clientes = string.IsNullOrWhiteSpace(Nit)
                ? await _clienteService.ObtenerTodosAsync()
                : await _clienteService.BuscarPorNitAsync(Nit.Trim());

            Clientes = clientes.Select(c => new ClienteListViewModel
            {
                Id = c.Id,
                NombreRazonSocial = c.NombreRazonSocial,
                Nit = c.Nit,
                CorreoElectronico = c.CorreoElectronico,
                Telefono = c.Telefono,
                Estado = c.Estado.ToString()
            }).ToList();
        }

        public async Task<IActionResult> OnPostToggleEstadoAsync(int id)
        {
            await _clienteService.CambiarEstadoAsync(id);
            return RedirectToPage(new { Nit });
        }
    }
}