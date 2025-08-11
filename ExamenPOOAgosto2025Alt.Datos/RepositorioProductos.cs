using ExamenPOOAgosto2025Alt.Entidades;
using ExamenPOOAgosto2025Alt.Ioc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPOOAgosto2025Alt.Datos
{
    public class RepositorioProductos : IRepositorioProductos
    {
        private Dictionary<int, Producto> productos;
        private int ultimoId;
        private readonly string rutaArchivo = "productos.txt";
        private readonly ArchivoSecuencialProducto archivo = new ArchivoSecuencialProducto();

        public RepositorioProductos()
        {
            var listaProductos = archivo.Leer(rutaArchivo);
            if (listaProductos.Any())
            {
                productos = listaProductos.ToDictionary(p => p.ProductoId);
                ultimoId = productos.Keys.Max();
            }
            else
            {
                productos = new Dictionary<int, Producto>
                {
                    {1, new Libro(1, "El Principito", 15.50m, 50, "Antoine de Saint-Exupéry", 96)},
                    {2, new Revista(2, "National Geographic", 8.75m, 25, 452, "Mensual")},
                    {3, new Diario(3, "La Nación", 1.50m, 100, new DateTime(2025, 8, 9))},
                    {4, new Libro(4, "Cien Años de Soledad", 20.00m, 30, "Gabriel García Márquez", 417)},
                    {5, new Revista(5, "Revista de Ciencia", 6.20m, 15, 120, "Trimestral")},
                    {6, new Diario(6, "Clarín", 1.80m, 120, new DateTime(2025, 8, 9))},
                    {7, new Libro(7, "1984", 12.99m, 45, "George Orwell", 328)},
                    {8, new Revista(8, "Sports Illustrated", 9.50m, 20, 201, "Semanal")},
                    {9, new Diario(9, "New York Times", 3.00m, 50, new DateTime(2025, 8, 9))},
                    {10, new Libro(10, "Don Quijote de la Mancha", 25.75m, 10, "Miguel de Cervantes", 863)},
                    {11, new Revista(11, "Vogue", 11.00m, 18, 550, "Mensual")},
                    {12, new Diario(12, "El País", 2.20m, 80, new DateTime(2025, 8, 9))},
                    {13, new Libro(13, "Harry Potter", 18.25m, 60, "J.K. Rowling", 223)},
                    {14, new Revista(14, "Time Magazine", 7.50m, 30, 1587, "Semanal")},
                    {15, new Diario(15, "Folha de S.Paulo", 2.50m, 60, new DateTime(2025, 8, 9))},
                    {16, new Libro(16, "El Señor de los Anillos", 30.00m, 22, "J.R.R. Tolkien", 1178)},
                    {17, new Revista(17, "Cocina Fácil", 5.99m, 40, 75, "Bimestral")},
                    {18, new Diario(18, "The Guardian", 2.80m, 70, new DateTime(2025, 8, 9))},
                    {19, new Libro(19, "Crimen y Castigo", 14.80m, 28, "Fiódor Dostoyevski", 672)},
                    {20, new Revista(20, "Motor Trend", 8.90m, 12, 345, "Mensual")}
                };
                ultimoId = productos.Keys.Max();
                archivo.Guardar(rutaArchivo, productos.Values.ToList());
            }
        }

        public IEnumerable<Producto> ObtenerTodos()
        {
            return productos.Values;
        }

        public Producto? ObtenerPorId(int id)
        {
            productos.TryGetValue(id, out Producto? producto);
            return producto;
        }

        public int ObtenerCantidad()
        {
            return productos.Count;
        }

        public IEnumerable<Producto> ObtenerPorTipo<TProducto>() where TProducto : Producto
        {
            return productos.Values.OfType<TProducto>();
        }

        public bool Agregar(Producto entidad)
        {
            if (entidad == null)
                return false;

            if (productos.Values.Any(p => p.Equals(entidad)))
                return false;

            if (entidad.ProductoId == 0)
            {
                entidad.ProductoId = ++ultimoId;
            }
            else
            {
                if (productos.ContainsKey(entidad.ProductoId))
                    return false;

                if (entidad.ProductoId > ultimoId)
                    ultimoId = entidad.ProductoId;
            }

            productos[entidad.ProductoId] = entidad;
            archivo.Guardar(rutaArchivo, productos.Values.ToList());
            return true;
        }

        public bool Borrar(Producto entidad)
        {
            if (entidad == null)
                return false;

            var resultado = productos.Remove(entidad.ProductoId);
            if (resultado)
                archivo.Guardar(rutaArchivo, productos.Values.ToList());
            return resultado;
        }

        public bool Actualizar(Producto entidad)
        {
            if (entidad == null || !productos.ContainsKey(entidad.ProductoId))
                return false;

            productos[entidad.ProductoId] = entidad;
            archivo.Guardar(rutaArchivo, productos.Values.ToList());
            return true;
        }

        public int ObtenerSiguienteId()
        {
            return ultimoId + 1;
        }

        public bool FueVendido(int productoId)
        {
            return false;
        }
    }
}

