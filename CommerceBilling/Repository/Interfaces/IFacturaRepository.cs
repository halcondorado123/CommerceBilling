using CommerceBilling.Domain.Entities;

namespace CommerceBilling.Repository.Interfaces
{
    public interface IFacturaRepository : IRepository<Factura>
    {
        Task<Factura?> GetFacturaCompletaAsync(int id);
        Task<List<Factura>> GetHistorialAsync(
            int? clienteId,
            DateTime? fechaInicio,
            DateTime? fechaFin);
    }
}