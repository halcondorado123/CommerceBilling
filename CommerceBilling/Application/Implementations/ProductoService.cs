using CommerceBilling.Application.DTOs;
using CommerceBilling.Application.Interfaces;
using CommerceBilling.Domain.Entities;
using CommerceBilling.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommerceBilling.Application.Implementations
{
    public class ProductoService : IProductoService
    {
        private readonly IRepository<Producto> _productoRepository;

        public ProductoService(IRepository<Producto> productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public async Task<List<Producto>> ObtenerTodosAsync()
            => await _productoRepository.GetAllAsync();

        public async Task<Producto?> ObtenerPorIdAsync(int id)
            => await _productoRepository.GetByIdAsync(id);

        public async Task CrearAsync(ProductoDto dto)
        {
            var producto = new Producto
            {
                Codigo = dto.Codigo,
                Descripcion = dto.Descripcion,
                PrecioUnitario = dto.PrecioUnitario,
                StockDisponible = dto.StockDisponible,
                Iva = dto.Iva
            };

            await _productoRepository.AddAsync(producto);
        }

        public async Task ActualizarAsync(int id, ProductoDto dto)
        {
            var existing = await _productoRepository.GetByIdAsync(id);

            if (existing is null)
                throw new Exception("Producto no encontrado.");

            existing.Codigo = dto.Codigo;
            existing.Descripcion = dto.Descripcion;
            existing.PrecioUnitario = dto.PrecioUnitario;
            existing.StockDisponible = dto.StockDisponible;
            existing.Iva = dto.Iva;

            await _productoRepository.UpdateAsync(existing);
        }

        public async Task EliminarAsync(int id)
        {
            try
            {
                await _productoRepository.DeleteAsync(id);
            }
            catch (DbUpdateException)
            {
                throw new Exception("No se puede eliminar este producto porque ya ha sido facturado.");
            }
        }


        public async Task ActualizarStockAsync(int id, int cantidad)
        {
            var producto = await _productoRepository.GetByIdAsync(id);

            if (producto is null)
                throw new Exception("Producto no encontrado.");

            producto.StockDisponible += cantidad;

            if (producto.StockDisponible < 0)
                throw new Exception("Stock inválido.");

            await _productoRepository.UpdateAsync(producto);
        }
    }

}