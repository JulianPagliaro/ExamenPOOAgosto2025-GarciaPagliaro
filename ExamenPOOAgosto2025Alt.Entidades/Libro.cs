using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPOOAgosto2025Alt.Entidades
{
    public class Libro : Producto
    {
        public string Autor { get; set; }
        public int CantPaginas { get; set; }

        public Libro(int productoId, string descripcion, decimal precio, int stock, string autor, int cantPaginas)
            : base(productoId, descripcion, precio, stock)
        {
            Autor = autor;
            CantPaginas = cantPaginas;
        }

        public override decimal AplicarDescuento()
        {
            return Precio * 0.85m; 
        }

        public override string MostrarDatos()
        {
            return base.MostrarDatos() +
                   $"\nAutor: {Autor}" +
                   $"\nCantidad de Páginas: {CantPaginas}" +
                   $"\nTipo: Libro" +
                   $"\nPrecio con descuento: ${AplicarDescuento():F2}";
        }
    }
}
