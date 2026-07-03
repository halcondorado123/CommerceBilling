using CommerceBilling.Domain.Entities;
using CommerceBilling.Repository.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CommerceBilling.Repository.Configurations
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NombreRazonSocial)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Nit)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.CorreoElectronico)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Direccion)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(x => x.Telefono)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.Estado)
                .HasConversion<int>()
                .IsRequired();

            builder.HasIndex(x => x.Nit)
                .IsUnique()
                .HasDatabaseName("IX_Clientes_Nit");

            builder.HasMany(x => x.Facturas)
                .WithOne(x => x.Cliente)
                .HasForeignKey(x => x.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(ClienteSeeder.Seed());
        }
    }
}