using CommerceBilling.Domain.Entities;
using CommerceBilling.Domain.Enums;

namespace CommerceBilling.Repository.Seeders
{
    public static class FacturaSeeder
    {
        public static List<Factura> Seed()
        {
            return new List<Factura>
            {
                new() { Id = 1, ClienteId = 1, FechaEmision = DateTime.UtcNow, Subtotal = 300000, TotalImpuestos = 57000, TotalGeneral = 357000, Estado = BillStatus.Activa },
                new() { Id = 2, ClienteId = 2, FechaEmision = DateTime.UtcNow, Subtotal = 500000, TotalImpuestos = 95000, TotalGeneral = 595000, Estado = BillStatus.Activa },
                new() { Id = 3, ClienteId = 3, FechaEmision = DateTime.UtcNow, Subtotal = 700000, TotalImpuestos = 133000, TotalGeneral = 833000, Estado = BillStatus.Activa },
                new() { Id = 4, ClienteId = 4, FechaEmision = DateTime.UtcNow, Subtotal = 200000, TotalImpuestos = 38000, TotalGeneral = 238000, Estado = BillStatus.Activa },
                new() { Id = 5, ClienteId = 5, FechaEmision = DateTime.UtcNow, Subtotal = 800000, TotalImpuestos = 152000, TotalGeneral = 952000, Estado = BillStatus.Activa },
                new() { Id = 6, ClienteId = 6, FechaEmision = DateTime.UtcNow, Subtotal = 1000000, TotalImpuestos = 190000, TotalGeneral = 1190000, Estado = BillStatus.Activa },
                new() { Id = 7, ClienteId = 7, FechaEmision = DateTime.UtcNow, Subtotal = 400000, TotalImpuestos = 76000, TotalGeneral = 476000, Estado = BillStatus.Activa },
                new() { Id = 8, ClienteId = 8, FechaEmision = DateTime.UtcNow, Subtotal = 600000, TotalImpuestos = 114000, TotalGeneral = 714000, Estado = BillStatus.Activa },
                new() { Id = 9, ClienteId = 9, FechaEmision = DateTime.UtcNow, Subtotal = 900000, TotalImpuestos = 171000, TotalGeneral = 1071000, Estado = BillStatus.Activa },
                new() { Id = 10, ClienteId = 10, FechaEmision = DateTime.UtcNow, Subtotal = 1200000, TotalImpuestos = 228000, TotalGeneral = 1428000, Estado = BillStatus.Activa }
            };
        }
    }
}
