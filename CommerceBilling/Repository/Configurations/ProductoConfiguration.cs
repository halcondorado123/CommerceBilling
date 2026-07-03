using CommerceBilling.Domain.Entities;
using CommerceBilling.Repository.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CommerceBilling.Repository.Configurations
{
    public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
    {
        public void Configure(EntityTypeBuilder<Producto> builder)
        {
            builder.ToTable("Productos");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Codigo)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Descripcion)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(x => x.PrecioUnitario)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.StockDisponible)
                .IsRequired();

            builder.Property(x => x.Iva)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.HasIndex(x => x.Codigo)
                .IsUnique()
                .HasDatabaseName("IX_Productos_Codigo");

            builder.HasData(ProductoSeeder.Seed());
        }
    }
}