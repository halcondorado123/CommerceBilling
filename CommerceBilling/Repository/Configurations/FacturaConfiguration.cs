using CommerceBilling.Domain.Entities;
using CommerceBilling.Repository.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CommerceBilling.Repository.Configurations
{
    public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
    {
        public void Configure(EntityTypeBuilder<Factura> builder)
        {
            builder.ToTable("Facturas");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.FechaEmision)
                .IsRequired();

            builder.Property(x => x.Subtotal)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.TotalImpuestos)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.TotalGeneral)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Estado)
                .HasConversion<int>()
                .IsRequired();

            builder.HasOne(x => x.Cliente)
                .WithMany(x => x.Facturas)
                .HasForeignKey(x => x.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Lineas)
                .WithOne(x => x.Factura)
                .HasForeignKey(x => x.FacturaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(FacturaSeeder.Seed());
        }
    }
}