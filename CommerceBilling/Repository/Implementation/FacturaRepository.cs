using CommerceBilling.Domain.Entities;
using CommerceBilling.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommerceBilling.Repository.Implementation
{
    public class FacturaRepository : Repository<Factura>, IFacturaRepository
    {
        public FacturaRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<List<Factura>> GetAllAsync()
            => await _context.Facturas
                .Include(f => f.Cliente)
                .ToListAsync();

        public async Task<Factura?> GetFacturaCompletaAsync(int id)
        {
            return await _context.Facturas
                .Include(x => x.Cliente)
                .Include(x => x.Lineas)
                    .ThenInclude(x => x.Producto)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Factura>> GetHistorialAsync(
            int? clienteId,
            DateTime? fechaInicio,
            DateTime? fechaFin)
        {
            var query = _context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.Lineas)
                .AsQueryable();

            if (clienteId.HasValue)
                query = query.Where(f => f.ClienteId == clienteId.Value);

            if (fechaInicio.HasValue)
                query = query.Where(f => f.FechaEmision >= fechaInicio.Value.Date);

            if (fechaFin.HasValue)
            {
                var finDia = fechaFin.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(f => f.FechaEmision <= finDia);
            }

            return await query
                .OrderByDescending(f => f.FechaEmision)
                .ToListAsync();
        }
    }
}