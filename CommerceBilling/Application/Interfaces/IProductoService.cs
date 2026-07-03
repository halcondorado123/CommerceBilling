using CommerceBilling.Application.DTOs;
using CommerceBilling.Domain.Entities;

namespace CommerceBilling.Application.Interfaces
{
    public interface IProductoService
    {
        Task<List<Producto>> ObtenerTodosAsync();
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task CrearAsync(ProductoDto dto);
        Task ActualizarAsync(int id, ProductoDto dto);
        Task EliminarAsync(int id);
        Task ActualizarStockAsync(int id, int cantidad);
    }
}
