using CommerceBilling.Application.Interfaces;
using CommerceBilling.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CommerceBilling.Pages.Facturas
{
    public class DetallesModel : PageModel
    {
        private readonly IFacturaService _facturaService;

        public DetallesModel(IFacturaService facturaService)
        {
            _facturaService = facturaService;
        }

        public Factura? Factura { get; set; }

        // Se llenan solo si venimos de un POST (Crear o Anular) que dejó un
        // mensaje en TempData. En una visualización normal (clic en "Ver
        // detalle" desde el listado) estas dos propiedades quedan en null,
        // por lo que la vista no dispara ningún SweetAlert.
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Factura = await _facturaService.ObtenerFacturaAsync(id);

            if (Factura is null)
            {
                TempData["Error"] = $"No se encontró la factura #{id}.";
                return RedirectToPage("Index");
            }

            // Leemos y eliminamos explícitamente: garantiza que el mensaje
            // se consuma una sola vez, sin importar si el usuario refresca
            // o vuelve a entrar a esta misma factura después.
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

            return Page();
        }

        // La factura solo se puede anular desde aquí. No existe un handler
        // "Editar" a propósito: la vista de Detalles es de solo lectura.
        public async Task<IActionResult> OnPostAnularAsync(int id)
        {
            try
            {
                await _facturaService.AnularFacturaAsync(id);
                TempData["Success"] = $"Factura #{id} anulada exitosamente.";
            }
            catch (Exception ex)
            {
                // Cubre, entre otros casos, el intento de anular una factura
                // que ya está Anulada (regla de negocio validada en el servicio).
                TempData["Error"] = ex.Message;
            }

            return RedirectToPage(new { id });
        }
    }
}
