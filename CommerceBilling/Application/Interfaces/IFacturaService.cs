using CommerceBilling.Application.DTOs;
using CommerceBilling.Domain.Entities;

namespace CommerceBilling.Application.Interfaces
{
    public interface IFacturaService
    {
        Task<Factura> CrearFacturaAsync(CrearFacturaDto dto);
        Task<Factura?> ObtenerFacturaAsync(int facturaId);
        Task<List<Factura>> ObtenerFacturasAsync();
        Task AnularFacturaAsync(int facturaId);

        Task<List<Factura>> ConsultarHistorialAsync(
            int? clienteId,
            DateTime? fechaInicio,
            DateTime? fechaFin);
    }
}