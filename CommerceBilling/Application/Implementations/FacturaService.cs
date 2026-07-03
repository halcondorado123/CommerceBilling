using CommerceBilling.Application.DTOs;
using CommerceBilling.Application.Interfaces;
using CommerceBilling.Domain.Entities;
using CommerceBilling.Domain.Enums;
using CommerceBilling.Repository.Interfaces;

namespace CommerceBilling.Application.Implementations
{
    public class FacturaService : IFacturaService
    {
        private readonly IRepository<Cliente> _clienteRepository;
        private readonly IRepository<Producto> _productoRepository;
        private readonly IFacturaRepository _facturaRepository;

        public FacturaService(
            IRepository<Cliente> clienteRepository,
            IRepository<Producto> productoRepository,
            IFacturaRepository facturaRepository)
        {
            _clienteRepository = clienteRepository;
            _productoRepository = productoRepository;
            _facturaRepository = facturaRepository;
        }

        public async Task<Factura> CrearFacturaAsync(CrearFacturaDto dto)
        {
            const decimal IVA_PORCENTAJE = 0.19m;

            var cliente = await _clienteRepository.GetByIdAsync(dto.ClienteId);

            if (cliente is null)
                throw new Exception("Cliente no encontrado.");

            if (cliente.Estado != ClientStatus.Activo)
                throw new Exception("Cliente no disponible para facturación.");

            // Traer y validar todos los productos primero
            var productosFacturar = new List<(Producto producto, int cantidad)>();

            foreach (var item in dto.Lineas)
            {
                var producto = await _productoRepository.GetByIdAsync(item.ProductoId);

                if (producto is null)
                    throw new Exception($"Producto {item.ProductoId} no encontrado.");

                Console.WriteLine($"Producto: {producto.Descripcion}");
                Console.WriteLine($"Stock BD: {producto.StockDisponible}");
                Console.WriteLine($"Cantidad solicitada: {item.Cantidad}");

                if (producto.StockDisponible < item.Cantidad)
                    throw new Exception(
                        $"Stock insuficiente para {producto.Descripcion}. " +
                        $"Disponible: {producto.StockDisponible}, Solicitado: {item.Cantidad}"
                    );

                productosFacturar.Add((producto, item.Cantidad));
            }

            var factura = new Factura
            {
                ClienteId = dto.ClienteId,
                FechaEmision = DateTime.UtcNow,
                Estado = BillStatus.Activa,
                Lineas = new List<LineaFactura>()
            };

            decimal subtotal = 0;
            decimal totalIva = 0;

            foreach (var item in productosFacturar)
            {
                var producto = item.producto;
                var cantidad = item.cantidad;

                decimal lineaSubtotal = producto.PrecioUnitario * cantidad;
                decimal lineaIva = lineaSubtotal * IVA_PORCENTAJE;
                decimal totalLinea = lineaSubtotal + lineaIva;

                factura.Lineas.Add(new LineaFactura
                {
                    ProductoId = producto.Id,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.PrecioUnitario,
                    Iva = 19,
                    ValorIva = lineaIva,
                    Subtotal = lineaSubtotal,
                    TotalLinea = totalLinea,
                    DescripcionProducto = producto.Descripcion,
                    Factura = factura
                });

                subtotal += lineaSubtotal;
                totalIva += lineaIva;
            }

            factura.Subtotal = subtotal;
            factura.TotalImpuestos = totalIva;
            factura.TotalGeneral = subtotal + totalIva;

            // Guardar factura primero
            await _facturaRepository.AddAsync(factura);

            // Descontar stock después
            foreach (var item in productosFacturar)
            {
                item.producto.StockDisponible -= item.cantidad;
                await _productoRepository.UpdateAsync(item.producto);
            }

            return factura;
        }

        public async Task<Factura?> ObtenerFacturaAsync(int facturaId)
        {
            return await _facturaRepository.GetFacturaCompletaAsync(facturaId);
        }

        public async Task<List<Factura>> ObtenerFacturasAsync()
        {
            return await _facturaRepository.GetAllAsync();
        }

        public async Task AnularFacturaAsync(int facturaId)
        {
            var factura = await _facturaRepository.GetFacturaCompletaAsync(facturaId);

            if (factura is null)
                throw new Exception("Factura no encontrada.");

            if (factura.Estado == BillStatus.Anulada)
                throw new Exception("La factura ya se encuentra anulada y no puede modificarse.");

            factura.Estado = BillStatus.Anulada;

            foreach (var linea in factura.Lineas)
            {
                var producto = await _productoRepository.GetByIdAsync(linea.ProductoId);

                if (producto is not null)
                {
                    producto.StockDisponible += linea.Cantidad;
                    await _productoRepository.UpdateAsync(producto);
                }
            }

            await _facturaRepository.UpdateAsync(factura);
        }

        public async Task<List<Factura>> ConsultarHistorialAsync(
    int? clienteId,
    DateTime? fechaInicio,
    DateTime? fechaFin)
        {
            return await _facturaRepository.GetHistorialAsync(clienteId, fechaInicio, fechaFin);
        }
    }
}
