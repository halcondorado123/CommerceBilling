namespace CommerceBilling.Application.DTOs
{
    public class CrearFacturaDto
    {
        public int ClienteId { get; set; }
        public List<LineaFacturaDto> Lineas { get; set; } = new();
    }
}
