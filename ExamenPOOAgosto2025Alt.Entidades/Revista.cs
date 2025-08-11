namespace ExamenPOOAgosto2025Alt.Entidades
{
    public class Revista : Producto
    {
        public int NumeroEdicion { get; set; }
        public string Periodicidad { get; set; }

        public Revista(int productoId, string descripcion, decimal precio, int stock, int numeroEdicion, string periodicidad)
            : base(productoId, descripcion, precio, stock)
        {
            NumeroEdicion = numeroEdicion;
            Periodicidad = periodicidad;
        }

        public override decimal AplicarDescuento()
        {
            if (Stock > 20)
            {
                return Precio * 0.90m;
            }
            return Precio;
        }

        public override string MostrarDatos()
        {
            return base.MostrarDatos() +
                   $"\nNúmero de Edición: {NumeroEdicion}" +
                   $"\nPeriodicidad: {Periodicidad}" +
                   $"\nTipo: Revista" +
                   $"\nPrecio con descuento: ${AplicarDescuento():F2}";
        }
    }
}
