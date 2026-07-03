using CommerceBilling.Application.DTOs;
using CommerceBilling.Application.Interfaces;
using CommerceBilling.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CommerceBilling.Pages.Productos
{
    public class EditarModel : PageModel
    {
        private readonly IProductoService _productoService;

        public EditarModel(IProductoService productoService)
        {
            _productoService = productoService;
        }

        [BindProperty]
        public ProductoViewModel Producto { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var producto = await _productoService.ObtenerPorIdAsync(id);

            if (producto == null)
                return RedirectToPage("Index");

            Producto = new ProductoViewModel
            {
                Id = producto.Id,
                Codigo = producto.Codigo,
                Descripcion = producto.Descripcion,
                PrecioUnitario = producto.PrecioUnitario,
                StockDisponible = producto.StockDisponible,
                Iva = producto.Iva
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var dto = new ProductoDto
            {
                Codigo = Producto.Codigo,
                Descripcion = Producto.Descripcion,
                PrecioUnitario = Producto.PrecioUnitario,
                StockDisponible = Producto.StockDisponible,
                Iva = Producto.Iva
            };

            try
            {
                await _productoService.ActualizarAsync(Producto.Id, dto);
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
        }
    }
}
