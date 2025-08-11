using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPOOAgosto2025Alt.Entidades
{
    public class Diario : Producto
    {
        public DateTime FechaPublicacion { get; set; }

        public Diario(int productoId, string descripcion, decimal precio, int stock, DateTime fechaPublicacion)
            : base(productoId, descripcion, precio, stock)
        {
            FechaPublicacion = fechaPublicacion;
        }

        public override decimal AplicarDescuento()
        {
            return Precio;
        }

        public override string MostrarDatos()
        {
            return base.MostrarDatos() +
                   $"\nFecha Publicación: {FechaPublicacion:dd/MM/yyyy}" +
                   $"\nTipo: Diario";
        }
    }
}
