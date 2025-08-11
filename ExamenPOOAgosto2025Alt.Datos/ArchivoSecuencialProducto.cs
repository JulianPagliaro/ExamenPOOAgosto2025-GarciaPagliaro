using ExamenPOOAgosto2025Alt.Datos;
using ExamenPOOAgosto2025Alt.Entidades;

namespace ExamenPOOAgosto2025Alt.Ioc
{
    public class ArchivoSecuencialProducto : IArchivo<Producto>
    {
        public void Guardar(string rutaArchivo, List<Producto> datos)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(rutaArchivo, false))
                {
                    foreach (var producto in datos)
                    {
                        string linea = ConvertirProductoALinea(producto);
                        writer.WriteLine(linea);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al guardar productos: {ex.Message}");
            }
        }

        public List<Producto> Leer(string rutaArchivo)
        {
            List<Producto> productos = new List<Producto>();

            if (!File.Exists(rutaArchivo))
                return productos;

            try
            {
                using (StreamReader reader = new StreamReader(rutaArchivo))
                {
                    string linea;
                    while ((linea = reader.ReadLine()) != null)
                    {
                        var producto = ConvertirLineaAProducto(linea);
                        if (producto != null)
                        {
                            productos.Add(producto);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al leer productos: {ex.Message}");
            }

            return productos;
        }

        private string ConvertirProductoALinea(Producto producto)
        {
            string campos = $"{producto.ProductoId}|{producto.Descripcion}|{producto.Precio}|{producto.Stock}";

            return producto switch
            {
                Libro libro => $"LIBRO|{campos}|{libro.Autor}|{libro.CantPaginas}",
                Revista revista => $"REVISTA|{campos}|{revista.NumeroEdicion}|{revista.Periodicidad}",
                Diario diario => $"DIARIO|{campos}|{diario.FechaPublicacion:yyyy-MM-dd}",
                _ => throw new InvalidOperationException($"Tipo de producto no soportado: {producto.GetType()}")
            };
        }

        private Producto? ConvertirLineaAProducto(string linea)
        {
            if (string.IsNullOrWhiteSpace(linea))
                return null;

            string[] partes = linea.Split('|');
            if (partes.Length < 5)
                return null;

            try
            {
                string tipo = partes[0];
                int id = int.Parse(partes[1]);
                string descripcion = partes[2];
                decimal precio = decimal.Parse(partes[3]);
                int stock = int.Parse(partes[4]);

                return tipo.ToUpper() switch
                {
                    "LIBRO" when partes.Length >= 7 =>
                        new Libro(id, descripcion, precio, stock, partes[5], int.Parse(partes[6])),

                    "REVISTA" when partes.Length >= 7 =>
                        new Revista(id, descripcion, precio, stock, int.Parse(partes[5]), partes[6]),

                    "DIARIO" when partes.Length >= 6 =>
                        new Diario(id, descripcion, precio, stock, DateTime.Parse(partes[5])),

                    _ => null
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error procesando línea '{linea}': {ex.Message}");
                return null;
            }
        }
    }
}