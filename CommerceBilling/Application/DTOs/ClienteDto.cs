using CommerceBilling.Domain.Enums;

namespace CommerceBilling.Application.DTOs
{
    public class ClienteDto
    {
        public string NombreRazonSocial { get; set; } = string.Empty;
        public string Nit { get; set; } = string.Empty;
        public string CorreoElectronico { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public ClientStatus Estado { get; set; }
    }
}
