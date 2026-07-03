using CommerceBilling.Domain.Entities;
using CommerceBilling.Domain.Enums;

namespace CommerceBilling.Repository.Seeders
{
    public static class ClienteSeeder
    {
        public static List<Cliente> Seed()
        {
            return new List<Cliente>
            {
                new() { Id = 1, NombreRazonSocial = "Cliente 1 SAS", Nit = "900000001", CorreoElectronico = "cliente1@mail.com", Direccion = "Calle 1", Telefono = "300000001", Estado = ClientStatus.Activo },
                new() { Id = 2, NombreRazonSocial = "Cliente 2 SAS", Nit = "900000002", CorreoElectronico = "cliente2@mail.com", Direccion = "Calle 2", Telefono = "300000002", Estado = ClientStatus.Activo },
                new() { Id = 3, NombreRazonSocial = "Cliente 3 SAS", Nit = "900000003", CorreoElectronico = "cliente3@mail.com", Direccion = "Calle 3", Telefono = "300000003", Estado = ClientStatus.Activo },
                new() { Id = 4, NombreRazonSocial = "Cliente 4 SAS", Nit = "900000004", CorreoElectronico = "cliente4@mail.com", Direccion = "Calle 4", Telefono = "300000004", Estado = ClientStatus.Activo },
                new() { Id = 5, NombreRazonSocial = "Cliente 5 SAS", Nit = "900000005", CorreoElectronico = "cliente5@mail.com", Direccion = "Calle 5", Telefono = "300000005", Estado = ClientStatus.Activo },
                new() { Id = 6, NombreRazonSocial = "Cliente 6 SAS", Nit = "900000006", CorreoElectronico = "cliente6@mail.com", Direccion = "Calle 6", Telefono = "300000006", Estado = ClientStatus.Activo },
                new() { Id = 7, NombreRazonSocial = "Cliente 7 SAS", Nit = "900000007", CorreoElectronico = "cliente7@mail.com", Direccion = "Calle 7", Telefono = "300000007", Estado = ClientStatus.Activo },
                new() { Id = 8, NombreRazonSocial = "Cliente 8 SAS", Nit = "900000008", CorreoElectronico = "cliente8@mail.com", Direccion = "Calle 8", Telefono = "300000008", Estado = ClientStatus.Activo },
                new() { Id = 9, NombreRazonSocial = "Cliente 9 SAS", Nit = "900000009", CorreoElectronico = "cliente9@mail.com", Direccion = "Calle 9", Telefono = "300000009", Estado = ClientStatus.Activo },
                new() { Id = 10, NombreRazonSocial = "Cliente 10 SAS", Nit = "900000010", CorreoElectronico = "cliente10@mail.com", Direccion = "Calle 10", Telefono = "300000010", Estado = ClientStatus.Activo }
            };
        }
    }
}
