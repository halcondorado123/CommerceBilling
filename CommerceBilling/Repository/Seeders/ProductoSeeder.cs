using CommerceBilling.Domain.Entities;

namespace CommerceBilling.Repository.Seeders
{
    public static class ProductoSeeder
    {
        public static List<Producto> Seed()
        {
            return new List<Producto>
            {
                new() { Id = 1, Codigo = "PRD001", Descripcion = "Producto 1", PrecioUnitario = 100000, StockDisponible = 20, Iva = 19000 },
                new() { Id = 2, Codigo = "PRD002", Descripcion = "Producto 2", PrecioUnitario = 200000, StockDisponible = 15, Iva = 38000 },
                new() { Id = 3, Codigo = "PRD003", Descripcion = "Producto 3", PrecioUnitario = 300000, StockDisponible = 30, Iva = 57000 },
                new() { Id = 4, Codigo = "PRD004", Descripcion = "Producto 4", PrecioUnitario = 400000, StockDisponible = 10, Iva = 76000 },
                new() { Id = 5, Codigo = "PRD005", Descripcion = "Producto 5", PrecioUnitario = 500000, StockDisponible = 8, Iva = 95000 },
                new() { Id = 6, Codigo = "PRD006", Descripcion = "Producto 6", PrecioUnitario = 600000, StockDisponible = 12, Iva = 114000 },
                new() { Id = 7, Codigo = "PRD007", Descripcion = "Producto 7", PrecioUnitario = 700000, StockDisponible = 25, Iva = 133000 },
                new() { Id = 8, Codigo = "PRD008", Descripcion = "Producto 8", PrecioUnitario = 800000, StockDisponible = 18, Iva = 152000 },
                new() { Id = 9, Codigo = "PRD009", Descripcion = "Producto 9", PrecioUnitario = 900000, StockDisponible = 5, Iva = 171000 },
                new() { Id = 10, Codigo = "PRD010", Descripcion = "Producto 10", PrecioUnitario = 1000000, StockDisponible = 50, Iva = 190000 }
            };
        }
    }
}
