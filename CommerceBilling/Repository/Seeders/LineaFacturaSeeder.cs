using CommerceBilling.Domain.Entities;

namespace CommerceBilling.Repository.Seeders
{
    public static class LineaFacturaSeeder
    {
        public static List<LineaFactura> Seed()
        {
            return new List<LineaFactura>
            {
                new() { Id = 1, FacturaId = 1, ProductoId = 1, Cantidad = 1, PrecioUnitario = 100000, Subtotal = 100000, ValorIva = 19000, TotalLinea = 119000 },
                new() { Id = 2, FacturaId = 1, ProductoId = 2, Cantidad = 1, PrecioUnitario = 200000, Subtotal = 200000, ValorIva = 38000, TotalLinea = 238000 },
                new() { Id = 3, FacturaId = 2, ProductoId = 3, Cantidad = 1, PrecioUnitario = 300000, Subtotal = 300000, ValorIva = 57000, TotalLinea = 357000 },
                new() { Id = 4, FacturaId = 2, ProductoId = 4, Cantidad = 1, PrecioUnitario = 200000, Subtotal = 200000, ValorIva = 38000, TotalLinea = 238000 },
                new() { Id = 5, FacturaId = 3, ProductoId = 5, Cantidad = 1, PrecioUnitario = 500000, Subtotal = 500000, ValorIva = 95000, TotalLinea = 595000 },
                new() { Id = 6, FacturaId = 3, ProductoId = 2, Cantidad = 1, PrecioUnitario = 200000, Subtotal = 200000, ValorIva = 38000, TotalLinea = 238000 },
                new() { Id = 7, FacturaId = 4, ProductoId = 1, Cantidad = 2, PrecioUnitario = 100000, Subtotal = 200000, ValorIva = 38000, TotalLinea = 238000 },
                new() { Id = 8, FacturaId = 5, ProductoId = 8, Cantidad = 1, PrecioUnitario = 800000, Subtotal = 800000, ValorIva = 152000, TotalLinea = 952000 },
                new() { Id = 9, FacturaId = 6, ProductoId = 10, Cantidad = 1, PrecioUnitario = 1000000, Subtotal = 1000000, ValorIva = 190000, TotalLinea = 1190000 },
                new() { Id = 10, FacturaId = 7, ProductoId = 4, Cantidad = 1, PrecioUnitario = 400000, Subtotal = 400000, ValorIva = 76000, TotalLinea = 476000 },
                new() { Id = 11, FacturaId = 8, ProductoId = 6, Cantidad = 1, PrecioUnitario = 600000, Subtotal = 600000, ValorIva = 114000, TotalLinea = 714000 },
                new() { Id = 12, FacturaId = 9, ProductoId = 9, Cantidad = 1, PrecioUnitario = 900000, Subtotal = 900000, ValorIva = 171000, TotalLinea = 1071000 },
                new() { Id = 13, FacturaId = 10, ProductoId = 10, Cantidad = 1, PrecioUnitario = 1000000, Subtotal = 1000000, ValorIva = 190000, TotalLinea = 1190000 },
                new() { Id = 14, FacturaId = 10, ProductoId = 2, Cantidad = 1, PrecioUnitario = 200000, Subtotal = 200000, ValorIva = 38000, TotalLinea = 238000 }
            };
        }
    }
}
