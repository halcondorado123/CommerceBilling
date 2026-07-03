using System.Text.Json;
using CommerceBilling.Application.DTOs;
using CommerceBilling.Application.Interfaces;
using CommerceBilling.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CommerceBilling.Pages.Facturas
{
    public class CrearModel : PageModel
    {
        private readonly IFacturaService _facturaService;
        private readonly IClienteService _clienteService;
        private readonly IProductoService _productoService;

        public CrearModel(
            IFacturaService facturaService,
            IClienteService clienteService,
            IProductoService productoService)
        {
            _facturaService = facturaService;
            _clienteService = clienteService;
            _productoService = productoService;
        }

        [BindProperty]
        public CrearFacturaViewModel Factura { get; set; } = new();

        public List<SelectListItem> ClientesDisponibles { get; set; } = new();

        public string ClientesJson { get; set; } = "[]";

        public string ProductosJson { get; set; } = "[]";

        public async Task OnGetAsync()
        {
            await CargarListasAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Factura.ClienteId <= 0)
            {
                ModelState.AddModelError("Factura.ClienteId", "Debe seleccionar un cliente.");
            }

            if (Factura.Lineas == null || !Factura.Lineas.Any())
            {
                ModelState.AddModelError("Factura.Lineas", "Debe agregar al menos un producto.");
            }
            else
            {
                for (int i = 0; i < Factura.Lineas.Count; i++)
                {
                    var linea = Factura.Lineas[i];

                    if (linea.ProductoId <= 0)
                    {
                        ModelState.AddModelError($"Factura.Lineas[{i}].ProductoId", "Producto obligatorio.");
                    }

                    if (linea.Cantidad <= 0)
                    {
                        ModelState.AddModelError($"Factura.Lineas[{i}].Cantidad", "Cantidad inválida.");
                    }
                }
            }

            // 🔴 SI HAY ERRORES → NO CONTINÚA
            if (!ModelState.IsValid)
            {
                await CargarListasAsync();
                return Page();
            }

            var dto = new CrearFacturaDto
            {
                ClienteId = Factura.ClienteId,
                Lineas = Factura.Lineas.Select(l => new LineaFacturaDto
                {
                    ProductoId = l.ProductoId,
                    Cantidad = l.Cantidad
                }).ToList()
            };

            try
            {
                var factura = await _facturaService.CrearFacturaAsync(dto);

                TempData["Success"] = $"Factura #{factura.Id} cargada exitosamente.";

                return RedirectToPage("Detalles", new { id = factura.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await CargarListasAsync();
                return Page();
            }
        }

        private async Task CargarListasAsync()
        {
            var clientes = await _clienteService.ObtenerTodosAsync();

            ClientesDisponibles = clientes
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.NombreRazonSocial} ({c.Nit})"
                })
                .ToList();

            // Serializado aparte para poder leer el Estado del cliente en JS
            // y bloquear el envío si está Inactivo o BloqueadoPorMora.
            ClientesJson = JsonSerializer.Serialize(clientes.Select(c => new
            {
                id = c.Id,
                nombreRazonSocial = c.NombreRazonSocial,
                nit = c.Nit,
                estado = (int)c.Estado,
                estadoTexto = c.Estado.ToString()
            }));

            var productos = await _productoService.ObtenerTodosAsync();
            ProductosJson = JsonSerializer.Serialize(productos.Select(p => new
            {
                id = p.Id,
                codigo = p.Codigo,
                descripcion = p.Descripcion,
                precioUnitario = p.PrecioUnitario,
                iva = p.Iva,
                stockDisponible = p.StockDisponible
            }));
        }
    }
}
