using CommerceBilling.Domain.Common;
using CommerceBilling.Domain.Enums;

namespace CommerceBilling.Domain.Entities
{
    public class Cliente : BaseEntity
    {
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
        public string NombreRazonSocial { get; set; } = string.Empty;
        public string Nit { get; set; } = null!;
        public string CorreoElectronico { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public ClientStatus Estado { get; set; } = ClientStatus.Activo;
        public List<Factura> Facturas { get; set; } = new();
    }
}
