using CommerceBilling.Application.Interfaces;
using CommerceBilling.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace CommerceBilling.Pages.Facturas
{
    public class HistorialModel : PageModel
    {
        private readonly IFacturaService _facturaService;
        private readonly IClienteService _clienteService;

        public HistorialModel(IFacturaService facturaService, IClienteService clienteService)
        {
            _facturaService = facturaService;
            _clienteService = clienteService;
        }

        [BindProperty(SupportsGet = true)]
        public int? ClienteId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Nit { get; set; }

        [BindProperty(SupportsGet = true)]
        [DataType(DataType.Date)]
        public DateTime? FechaInicio { get; set; }

        [BindProperty(SupportsGet = true)]
        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }

        public List<Cliente> Clientes { get; set; } = new();
        public List<Factura> Resultados { get; set; } = new();
        public bool BusquedaRealizada { get; set; }
        public string? MensajeNit { get; set; }

        public async Task OnGetAsync()
        {
            Clientes = await _clienteService.ObtenerTodosAsync();

            // Si se escribió un NIT, resuelve el ClienteId a partir de él
            // (tiene prioridad sobre el <select>, en caso de que ambos vengan)
            if (!string.IsNullOrWhiteSpace(Nit))
            {
                var cliente = await _clienteService.BuscarPorNitExactoAsync(Nit.Trim());

                if (cliente is null)
                {
                    MensajeNit = $"No se encontró ningún cliente con el NIT \"{Nit}\".";
                    BusquedaRealizada = true;
                    return;
                }

                ClienteId = cliente.Id;
            }

            if (ClienteId.HasValue || FechaInicio.HasValue || FechaFin.HasValue)
            {
                BusquedaRealizada = true;
                Resultados = await _facturaService.ConsultarHistorialAsync(
                    ClienteId, FechaInicio, FechaFin);
            }
        }
    }
}