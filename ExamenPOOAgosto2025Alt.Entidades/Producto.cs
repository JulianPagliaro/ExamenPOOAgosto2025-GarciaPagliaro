namespace ExamenPOOAgosto2025Alt.Entidades
{
    public abstract class Producto
    {
        public int ProductoId { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        public Producto(int productoId, string descripcion, decimal precio, int stock)
        {
            ProductoId = productoId;
            Descripcion = descripcion;
            Precio = precio;
            Stock = stock;
        }

        public abstract decimal AplicarDescuento();

        public virtual string MostrarDatos()
        {
            return $"ID: {ProductoId}\n" +
                   $"Descripción: {Descripcion}\n" +
                   $"Precio: ${Precio:F2}\n" +
                   $"Stock: {Stock}";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Producto other = (Producto)obj;
            return ProductoId == other.ProductoId &&
                   Descripcion == other.Descripcion;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ProductoId, Descripcion, GetType());
        }
    }
}
