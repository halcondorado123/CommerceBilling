using CommerceBilling.Application.DTOs;
using CommerceBilling.Application.Interfaces;
using CommerceBilling.Domain.Enums;
using CommerceBilling.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CommerceBilling.Pages.Clientes
{
    public class EditarModel : PageModel
    {
        private readonly IClienteService _clienteService;

        public EditarModel(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [BindProperty]
        public ClienteViewModel Cliente { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var cliente = await _clienteService.ObtenerPorIdAsync(id);

            if (cliente == null)
                return RedirectToPage("/Clientes/Index");

            Cliente = new ClienteViewModel
            {
                Id = cliente.Id,
                NombreRazonSocial = cliente.NombreRazonSocial,
                Nit = cliente.Nit,
                CorreoElectronico = cliente.CorreoElectronico,
                Direccion = cliente.Direccion,
                Telefono = cliente.Telefono,
                Estado = Cliente.Estado
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
                return Page();

            var dto = new ClienteDto
            {
                NombreRazonSocial = Cliente.NombreRazonSocial,
                Nit = Cliente.Nit,
                CorreoElectronico = Cliente.CorreoElectronico,
                Direccion = Cliente.Direccion,
                Telefono = Cliente.Telefono,
                Estado = Cliente.Estado
            };

            try
            {
                await _clienteService.ActualizarAsync(id, dto);
                return RedirectToPage("/Clientes/Index");
            }
            catch (Exception ex)
            {
                if (ex.Message == "El NIT ingresado ya está registrado.")
                {
                    ModelState.AddModelError(
                        "Cliente.Nit",
                        ex.Message);
                }
                else
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Ocurrió un error al actualizar el cliente.");
                }

                return Page();
            }
        }
    }
}
