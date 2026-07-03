using CommerceBilling.Domain.Entities;

namespace CommerceBilling.Repository.Interfaces
{
    public interface IClienteRepository : IRepository<Cliente>
    {
        Task<Cliente?> GetByNitAsync(string nit);
        Task<List<Cliente>> BuscarPorNitAsync(string nit);
    }
}