using CommerceBilling.Application.Interfaces;
using CommerceBilling.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CommerceBilling.Pages.Clientes
{
    public class DetallesModel : PageModel
    {
        private readonly IClienteService _clienteService;

        public DetallesModel(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        public ClienteDetalleViewModel? Cliente { get; set; }

        public async Task OnGetAsync(int id)
        {
            var cliente = await _clienteService.ObtenerPorIdAsync(id);

            if (cliente == null)
            {
                Cliente = null;
                return;
            }

            Cliente = new ClienteDetalleViewModel
            {
                Id = cliente.Id,
                NombreRazonSocial = cliente.NombreRazonSocial,
                Nit = cliente.Nit,
                CorreoElectronico = cliente.CorreoElectronico,
                Direccion = cliente.Direccion,
                Telefono = cliente.Telefono,
                Estado = cliente.Estado.ToString()
            };
        }
    }
}
