using CommerceBilling.Domain.Entities;
using CommerceBilling.Repository.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CommerceBilling.Repository.Configurations
{
    public class LineaFacturaConfiguration : IEntityTypeConfiguration<LineaFactura>
    {
        public void Configure(EntityTypeBuilder<LineaFactura> builder)
        {
            builder.ToTable("LineasFactura");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Cantidad)
                .IsRequired();

            builder.Property(x => x.PrecioUnitario)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Iva)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Subtotal)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.ValorIva)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.TotalLinea)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.HasOne(x => x.Factura)
                .WithMany(x => x.Lineas)
                .HasForeignKey(x => x.FacturaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Producto)
                .WithMany()
                .HasForeignKey(x => x.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(LineaFacturaSeeder.Seed());
        }
    }
}