using CommerceBilling.Application.DTOs;
using CommerceBilling.Application.Interfaces;
using CommerceBilling.Domain.Entities;
using CommerceBilling.Domain.Enums;
using CommerceBilling.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommerceBilling.Application.Implementations
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<List<Cliente>> ObtenerTodosAsync()
            => await _clienteRepository.GetAllAsync();

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
            => await _clienteRepository.GetByIdAsync(id);

        public async Task<Cliente?> BuscarPorNitExactoAsync(string nit)
            => await _clienteRepository.GetByNitAsync(nit);

        public async Task<List<Cliente>> BuscarPorNitAsync(string nit)
            => await _clienteRepository.BuscarPorNitAsync(nit);

        public async Task CrearAsync(ClienteDto dto)
        {
            try
            {
                var cliente = new Cliente
                {
                    NombreRazonSocial = dto.NombreRazonSocial,
                    Nit = dto.Nit,
                    CorreoElectronico = dto.CorreoElectronico,
                    Direccion = dto.Direccion,
                    Telefono = dto.Telefono,
                    Estado = ClientStatus.Activo
                };

                await _clienteRepository.AddAsync(cliente);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.Message.Contains("IX_Clientes_Nit") == true)
                    throw new Exception("El NIT ingresado ya está registrado.");

                throw;
            }
        }

        public async Task ActualizarAsync(int id, ClienteDto dto)
        {
            var existing = await _clienteRepository.GetByIdAsync(id);

            if (existing is null)
                throw new Exception("Cliente no encontrado.");

            existing.NombreRazonSocial = dto.NombreRazonSocial;
            existing.Nit = dto.Nit;
            existing.CorreoElectronico = dto.CorreoElectronico;
            existing.Direccion = dto.Direccion;
            existing.Telefono = dto.Telefono;
            existing.Estado = dto.Estado;

            try
            {
                await _clienteRepository.UpdateAsync(existing);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.Message.Contains("IX_Clientes_Nit") == true)
                    throw new Exception("El NIT ingresado ya está registrado.");

                throw;
            }
        }

        public async Task EliminarAsync(int id)
            => await _clienteRepository.DeleteAsync(id);

        public async Task CambiarEstadoAsync(int id)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);

            if (cliente is null)
                throw new Exception("Cliente no encontrado.");

            cliente.Estado = cliente.Estado == ClientStatus.Activo
                ? ClientStatus.Inactivo
                : ClientStatus.Activo;

            await _clienteRepository.UpdateAsync(cliente);
        }
    }
}