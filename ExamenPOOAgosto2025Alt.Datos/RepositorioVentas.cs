using ExamenPOOAgosto2025Alt.Entidades;

namespace ExamenPOOAgosto2025Alt.Datos
{
    public class RepositorioVentas : IRepositorioVentas
    {
        private List<Venta> ventas;
        private readonly IRepositorioProductos repositorioProductos;

        public RepositorioVentas(IRepositorioProductos repositorioProductos)
        {
            this.repositorioProductos = repositorioProductos;
            ventas = new List<Venta>();
        }

        public void Agregar(Venta venta)
        {
            if (venta != null)
            {
                ventas.Add(venta);
            }
        }

        public void RealizarVenta(int productoId, int cantidad)
        {
            var producto = repositorioProductos.ObtenerPorId(productoId);

            if (producto == null)
                throw new InvalidOperationException($"No se encontró el producto con ID {productoId}");

            if (producto.Stock < cantidad)
                throw new InvalidOperationException($"Stock insuficiente. Stock disponible: {producto.Stock}");

            decimal precioConDescuento = producto.AplicarDescuento();
            var venta = new Venta(productoId, producto.Descripcion, cantidad, precioConDescuento);

            Agregar(venta);

            producto.Stock -= cantidad;
            repositorioProductos.Actualizar(producto);
        }

        public IEnumerable<Venta> ObtenerTodas()
        {
            return ventas;
        }

        public IEnumerable<Venta> ObtenerPorProducto(int productoId)
        {
            return ventas.Where(v => v.ProductoId == productoId);
        }

        public bool ProductoFueVendido(int productoId)
        {
            return ventas.Any(v => v.ProductoId == productoId);
        }
    }
}

