using CommerceBilling.Application.DTOs;
using CommerceBilling.Application.Interfaces;
using CommerceBilling.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CommerceBilling.Pages.Productos
{
    public class CrearModel : PageModel
    {
        private readonly IProductoService _productoService;

        public CrearModel(IProductoService productoService)
        {
            _productoService = productoService;
        }

        [BindProperty]
        public ProductoViewModel Producto { get; set; } = new();

        // Lista de mensajes de validación para mostrar en el SweetAlert de
        // advertencia cuando falten campos o algún valor sea inválido.
        public List<string> ErroresValidacion { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErroresValidacion = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Page();
            }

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
                await _productoService.CrearAsync(dto);
                TempData["Success"] = $"Producto \"{Producto.Descripcion}\" creado exitosamente.";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ErroresValidacion.Add(ex.Message);
                return Page();
            }
        }
    }
}