using CommerceBilling.Application.DTOs;
using CommerceBilling.Application.Interfaces;
using CommerceBilling.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CommerceBilling.Pages.Clientes
{
    public class CrearModel : PageModel
    {
        private readonly IClienteService _clienteService;

        public CrearModel(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [BindProperty]
        public ClienteViewModel Cliente { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var dto = new ClienteDto
            {
                NombreRazonSocial = Cliente.NombreRazonSocial,
                Nit = Cliente.Nit,
                CorreoElectronico = Cliente.CorreoElectronico,
                Direccion = Cliente.Direccion,
                Telefono = Cliente.Telefono
            };

            try
            {
                await _clienteService.CrearAsync(dto);

                return RedirectToPage("/Clientes/Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
        }
    }
}