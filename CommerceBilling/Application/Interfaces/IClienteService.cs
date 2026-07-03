using CommerceBilling.Application.DTOs;
using CommerceBilling.Domain.Entities;

namespace CommerceBilling.Application.Interfaces
{
    public interface IClienteService
    {
        Task<List<Cliente>> ObtenerTodosAsync();
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task CrearAsync(ClienteDto dto);
        Task ActualizarAsync(int id, ClienteDto dto);
        Task EliminarAsync(int id);
        Task CambiarEstadoAsync(int id);

        Task<Cliente?> BuscarPorNitExactoAsync(string nit);
        Task<List<Cliente>> BuscarPorNitAsync(string nit);
    }
}