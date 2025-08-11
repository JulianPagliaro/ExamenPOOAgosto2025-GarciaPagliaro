using ExamenPOOAgosto2025Alt.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPOOAgosto2025Alt.Datos
{
    public interface IRepositorioVentas
    {
        void Agregar(Venta venta);
        void RealizarVenta(int productoId, int cantidad);
        IEnumerable<Venta> ObtenerTodas();
        IEnumerable<Venta> ObtenerPorProducto(int productoId);
        bool ProductoFueVendido(int productoId);
    }
}
