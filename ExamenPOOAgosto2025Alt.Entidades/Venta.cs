using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPOOAgosto2025Alt.Entidades
{
    public class Venta
    {
        public DateTime FechaVenta { get; set; }
        public string Descripcion { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int ProductoId { get; set; }

        public decimal Total => Cantidad * PrecioUnitario;

        public Venta(int productoId, string descripcionProducto, int cantidad, decimal precioUnitario)
        {
            FechaVenta = DateTime.Now;
            ProductoId = productoId;
            Descripcion = $"Venta de {descripcionProducto}";
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
        }

        public Venta(DateTime fechaVenta, string descripcion, int cantidad, decimal precioUnitario, int productoId)
        {
            FechaVenta = fechaVenta;
            Descripcion = descripcion;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
            ProductoId = productoId;
        }

        public override string ToString()
        {
            return $"Fecha: {FechaVenta:dd/MM/yyyy HH:mm}\n" +
                   $"Descripción: {Descripcion}\n" +
                   $"Cantidad: {Cantidad}\n" +
                   $"Precio Unitario: ${PrecioUnitario:F2}\n" +
                   $"Total: ${Total:F2}";
        }
    }
}