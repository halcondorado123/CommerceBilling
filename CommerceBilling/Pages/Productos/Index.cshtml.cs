using CommerceBilling.Application.Interfaces;
using CommerceBilling.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CommerceBilling.Pages.Productos
{
    public class IndexModel : PageModel
    {
        private readonly IProductoService _productoService;

        public IndexModel(IProductoService productoService)
        {
            _productoService = productoService;
        }

        public List<Producto> Productos { get; set; } = new();
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            Productos = await _productoService.ObtenerTodosAsync();

            if (TempData.TryGetValue("Success", out var success))
            {
                SuccessMessage = success as string;
                TempData.Remove("Success");
            }

            if (TempData.TryGetValue("Error", out var error))
            {
                ErrorMessage = error as string;
                TempData.Remove("Error");
            }
        }

        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            try
            {
                await _productoService.EliminarAsync(id);
                TempData["Success"] = "Producto eliminado exitosamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToPage();
        }
    }
}