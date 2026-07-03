using CommerceBilling.Domain.Entities;
using CommerceBilling.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommerceBilling.Repository.Implementation
{
    public class ClienteRepository : Repository<Cliente>, IClienteRepository
    {
        public ClienteRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Cliente?> GetByNitAsync(string nit)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.Nit == nit);
        }

        public async Task<List<Cliente>> BuscarPorNitAsync(string nit)
        {
            if (string.IsNullOrWhiteSpace(nit))
                return await _context.Clientes
                    .OrderBy(c => c.NombreRazonSocial)
                    .ToListAsync();

            return await _context.Clientes
                .Where(c => c.Nit.Contains(nit))
                .OrderBy(c => c.NombreRazonSocial)
                .ToListAsync();
        }
    }
}