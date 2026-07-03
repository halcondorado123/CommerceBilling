using CommerceBilling.Application.Interfaces;
using CommerceBilling.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CommerceBilling.Pages.Clientes
{
    public class EliminarModel : PageModel
    {
        private readonly IClienteService _clienteService;

        public EliminarModel(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [BindProperty]
        public ClienteListViewModel? Cliente { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var cliente = await _clienteService.ObtenerPorIdAsync(id);

            if (cliente == null)
            {
                Cliente = null;
                return Page();
            }

            Cliente = new ClienteListViewModel
            {
                Id = cliente.Id,
                NombreRazonSocial = cliente.NombreRazonSocial,
                Nit = cliente.Nit,
                CorreoElectronico = cliente.CorreoElectronico,
                Telefono = cliente.Telefono,
                Estado = cliente.Estado.ToString()
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            try
            {
                await _clienteService.EliminarAsync(id);
                return RedirectToPage("/Clientes/Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                var cliente = await _clienteService.ObtenerPorIdAsync(id);
                if (cliente != null)
                {
                    Cliente = new ClienteListViewModel
                    {
                        Id = cliente.Id,
                        NombreRazonSocial = cliente.NombreRazonSocial,
                        Nit = cliente.Nit,
                        CorreoElectronico = cliente.CorreoElectronico,
                        Telefono = cliente.Telefono,
                        Estado = cliente.Estado.ToString()
                    };
                }

                return Page();
            }
        }
    }
}
