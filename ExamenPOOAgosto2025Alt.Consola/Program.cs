using ExamenPOOAgosto2025Alt.Datos;
using ExamenPOOAgosto2025Alt.Entidades;

namespace ExamenPOOAgosto2025Alt.Consola
{
    internal class Program
    {
        private static IRepositorioProductos repositorioProductos;
        private static IRepositorioVentas repositorioVentas;
        static void Main(string[] args)
        {
            repositorioProductos = new RepositorioProductos();
            repositorioVentas = new RepositorioVentas(repositorioProductos);

            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("╔═════════════════════════╗");
                Console.WriteLine("║    MENÚ PRINCIPAL       ║");
                Console.WriteLine("╠═════════════════════════╣");
                Console.WriteLine("║ 1 - Listar Todos        ║");
                Console.WriteLine("║ 2 - Listar por Tipos    ║");
                Console.WriteLine("║ 3 - Agregar Producto    ║");
                Console.WriteLine("║ 4 - Borrar Producto     ║");
                Console.WriteLine("║ 5 - Editar Producto     ║");
                Console.WriteLine("║ 6 - Ventas              ║");
                Console.WriteLine("║ Q - Salir               ║");
                Console.WriteLine("╚═════════════════════════╝");
                Console.WriteLine("\nSeleccione una opción:");

                string? opcionSeleccionada = Console.ReadLine();

                switch (opcionSeleccionada)
                {
                    case "1":
                        Console.WriteLine("Opción 1 seleccionada: Listar Todos.");
                        ListarTodosLosProductos();
                        break;
                    case "2":
                        Console.WriteLine("Opción 2 seleccionada: Listar por Tipos.");
                        ListarPorTipo();
                        break;
                    case "3":
                        Console.WriteLine("Opción 3 seleccionada: Agregar Producto.");
                        AgregarProducto();
                        break;
                    case "4":
                        Console.WriteLine("Opción 4 seleccionada: Borrar Producto.");
                        BorrarProducto();
                        break;
                    case "5":
                        Console.WriteLine("Opción 5 seleccionada: Editar Producto.");
                        EditarProducto();
                        break;
                    case "6":
                        Console.WriteLine("Opción 6 seleccionada: Ventas.");
                        VentasProducto();
                        break;

                    case "Q":
                    case "q":
                        continuar = false;
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        // Manejo de opciones inválidas
                        Console.WriteLine("Opción inválida. Por favor, seleccione una opción del 1 al 5.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey();
                }
            }
        }

        private static void VentasProducto()
        {
            Console.WriteLine("=== REALIZAR VENTA ===\n");

            ListarTodosLosProductos();

            Console.Write("\nIngrese el ID del producto a vender: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var producto = repositorioProductos.ObtenerPorId(id);
            if (producto == null)
            {
                Console.WriteLine("Producto no encontrado.");
                return;
            }

            Console.Write($"Ingrese cantidad a vender (Stock disponible: {producto.Stock}): ");
            if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
            {
                Console.WriteLine("Cantidad inválida.");
                return;
            }

            if (cantidad > producto.Stock)
            {
                Console.WriteLine("No hay suficiente stock disponible.");
                return;
            }

            decimal precioUnitario = producto.AplicarDescuento();
            decimal total = precioUnitario * cantidad;

            Console.WriteLine($"\n=== RESUMEN DE VENTA ===");
            Console.WriteLine($"Producto: {producto.Descripcion}");
            Console.WriteLine($"Precio unitario (con descuento): ${precioUnitario:F2}");
            Console.WriteLine($"Cantidad: {cantidad}");
            Console.WriteLine($"Total a pagar: ${total:F2}");

            Console.Write("\n¿Confirma la venta? (S/N): ");
            var confirmacion = Console.ReadLine();
            if (confirmacion?.ToUpper() != "S")
            {
                Console.WriteLine("Venta cancelada.");
                return;
            }

            try
            {
                repositorioVentas.RealizarVenta(id, cantidad);
                Console.WriteLine("\n✓ Venta realizada con éxito.");
                Console.WriteLine(producto.MostrarDatos());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al realizar la venta: {ex.Message}");
            }
        }


        private static void EditarProducto()
        {
            Console.WriteLine("=== EDITAR PRODUCTO ===\n");

            var productos = repositorioProductos.ObtenerTodos();
            if (!productos.Any())
            {
                Console.WriteLine("No hay productos disponibles para editar.");
                return;
            }

            Console.WriteLine("Productos disponibles:");
            foreach (var producto in productos)
            {
                Console.WriteLine($"ID: {producto.ProductoId} - {producto.Descripcion} - ${producto.Precio}");
            }

            Console.Write("\nIngrese el ID del producto a editar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var productoAEditar = repositorioProductos.ObtenerPorId(id);
            if (productoAEditar == null)
            {
                Console.WriteLine("Producto no encontrado.");
                return;
            }

            Console.WriteLine($"\nEditando:\n{productoAEditar.MostrarDatos()}");
            Console.WriteLine("\n¿Qué desea editar?");
            Console.WriteLine("1. Descripción");
            Console.WriteLine("2. Precio");
            Console.WriteLine("3. Stock");

            if (productoAEditar is Libro)
            {
                Console.WriteLine("4. Autor");
                Console.WriteLine("5. Cantidad de páginas");
            }
            else if (productoAEditar is Revista)
            {
                Console.WriteLine("4. Número de edición");
                Console.WriteLine("5. Periodicidad");
            }
            else if (productoAEditar is Diario)
            {
                Console.WriteLine("4. Fecha de publicación");
            }

            Console.Write("Seleccione una opción: ");
            if (!int.TryParse(Console.ReadLine(), out int opcion))
            {
                Console.WriteLine("Opción inválida.");
                return;
            }

            bool editado = false;

            switch (opcion)
            {
                case 1:
                    Console.Write("Nueva descripción: ");
                    string nuevaDescripcion = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nuevaDescripcion))
                    {
                        productoAEditar.Descripcion = nuevaDescripcion;
                        editado = true;
                    }
                    break;

                case 2:
                    Console.Write("Nuevo precio: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal nuevoPrecio) && nuevoPrecio > 0)
                    {
                        productoAEditar.Precio = nuevoPrecio;
                        editado = true;
                    }
                    else
                    {
                        Console.WriteLine("Precio inválido.");
                        return;
                    }
                    break;

                case 3:
                    Console.Write("Nuevo stock: ");
                    if (int.TryParse(Console.ReadLine(), out int nuevoStock) && nuevoStock >= 0)
                    {
                        productoAEditar.Stock = nuevoStock;
                        editado = true;
                    }
                    else
                    {
                        Console.WriteLine("Stock inválido.");
                        return;
                    }
                    break;

                case 4:
                    if (productoAEditar is Libro libro)
                    {
                        Console.Write("Nuevo autor: ");
                        string nuevoAutor = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(nuevoAutor))
                        {
                            libro.Autor = nuevoAutor;
                            editado = true;
                        }
                    }
                    else if (productoAEditar is Revista revista)
                    {
                        Console.Write("Nuevo número de edición: ");
                        if (int.TryParse(Console.ReadLine(), out int nuevoNumero))
                        {
                            revista.NumeroEdicion = nuevoNumero;
                            editado = true;
                        }
                        else
                        {
                            Console.WriteLine("Número de edición inválido.");
                            return;
                        }
                    }
                    else if (productoAEditar is Diario diario)
                    {
                        Console.Write("Nueva fecha de publicación (dd/MM/yyyy): ");
                        if (DateTime.TryParse(Console.ReadLine(), out DateTime nuevaFecha))
                        {
                            diario.FechaPublicacion = nuevaFecha;
                            editado = true;
                        }
                        else
                        {
                            Console.WriteLine("Fecha inválida.");
                            return;
                        }
                    }
                    break;

                case 5:
                    if (productoAEditar is Libro libroP)
                    {
                        Console.Write("Nueva cantidad de páginas: ");
                        if (int.TryParse(Console.ReadLine(), out int nuevasPaginas) && nuevasPaginas > 0)
                        {
                            libroP.CantPaginas = nuevasPaginas;
                            editado = true;
                        }
                        else
                        {
                            Console.WriteLine("Cantidad de páginas inválida.");
                            return;
                        }
                    }
                    else if (productoAEditar is Revista revistaP)
                    {
                        Console.Write("Nueva periodicidad: ");
                        string nuevaPeriodicidad = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(nuevaPeriodicidad))
                        {
                            revistaP.Periodicidad = nuevaPeriodicidad;
                            editado = true;
                        }
                    }
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    return;
            }

            Console.Write("\n¿Confirmar los cambios? (S/N): ");
            string confirmacion = Console.ReadLine()?.ToUpper();

            if (confirmacion != "S" && confirmacion != "SI")
            {
                Console.WriteLine("Edición cancelada.");
                return;
            }

            if (editado && repositorioProductos.Actualizar(productoAEditar))
            {
                Console.WriteLine("\n✓ Producto editado exitosamente:");
                Console.WriteLine(productoAEditar.MostrarDatos());
            }
            else if (editado)
            {
                Console.WriteLine("Error al actualizar el producto.");
            }
            else
            {
                Console.WriteLine("No se realizaron cambios.");
            }
        }


        private static void BorrarProducto()
        {
            Console.WriteLine("=== ELIMINAR PRODUCTO ===\n");

            ListarTodosLosProductos();

            Console.Write("\nIngrese el ID del producto a borrar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var producto = repositorioProductos.ObtenerPorId(id);
            if (producto == null)
            {
                Console.WriteLine("Producto no encontrado.");
                return;
            }

            if (repositorioVentas.ObtenerTodas().Any(v => v.ProductoId == id))
            {
                Console.WriteLine("No se puede borrar un producto que ya haya sido vendido.");
                return;
            }

            Console.Write("¿Confirma la eliminación? (S/N): ");
            var confirmacion = Console.ReadLine();
            if (confirmacion?.ToUpper() != "S") return;

            if (repositorioProductos.Borrar(producto))
            {
                Console.WriteLine("\n✓ Producto eliminado con éxito:");
                Console.WriteLine(producto.MostrarDatos());
            }
            else
            {
                Console.WriteLine("Error: No se pudo eliminar el producto.");
            }
        }


        private static void AgregarProducto()
        {
            Console.WriteLine("=== AGREGAR NUEVO PRODUCTO ===\n");

            Console.WriteLine("Tipos de productos disponibles:");
            Console.WriteLine("1. Libro");
            Console.WriteLine("2. Revista");
            Console.WriteLine("3. Diario");
            Console.Write("Selecciona el tipo de producto: ");

            if (!int.TryParse(Console.ReadLine(), out int tipo) || tipo < 1 || tipo > 3)
            {
                Console.WriteLine("Tipo inválido.");
                return;
            }

            Console.Write("Ingrese la descripción del producto: ");
            string? descripcion = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                Console.WriteLine("Error: La descripción es requerida.");
                return;
            }

            Console.Write("Ingrese el precio del producto: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal precio) || precio <= 0)
            {
                Console.WriteLine("Error: El precio debe ser un número positivo.");
                return;
            }

            Console.Write("Ingrese el stock del producto: ");
            if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0)
            {
                Console.WriteLine("Error: El stock debe ser un número entero no negativo.");
                return;
            }

            Producto? nuevoProducto = tipo switch
            {
                1 => CrearLibro(0, descripcion, precio, stock),
                2 => CrearRevista(0, descripcion, precio, stock),
                3 => CrearDiario(0, descripcion, precio, stock),
                _ => null
            };

            if (nuevoProducto == null)
            {
                Console.WriteLine("Error al crear el producto.");
                return;
            }

            if (repositorioProductos.Agregar(nuevoProducto))
            {
                Console.WriteLine("\n✓ Producto agregado exitosamente:");
                Console.WriteLine(nuevoProducto.MostrarDatos());
            }
            else
            {
                Console.WriteLine("Error: No se pudo agregar el producto. Puede que ya exista un producto igual.");
            }
        }

        static Libro CrearLibro(int id, string descripcion, decimal precio, int stock)
        {
            Console.Write("Autor: ");
            string autor = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(autor))
            {
                autor = "Autor Desconocido";
            }

            Console.Write("Cantidad de páginas: ");
            if (!int.TryParse(Console.ReadLine(), out int paginas) || paginas <= 0)
            {
                Console.WriteLine("Usando 100 páginas por defecto.");
                paginas = 100;
            }

            return new Libro(id, descripcion, precio, stock, autor, paginas);
        }

        static Revista CrearRevista(int id, string descripcion, decimal precio, int stock)
        {
            Console.Write("Número de edición: ");
            if (!int.TryParse(Console.ReadLine(), out int numeroEdicion))
            {
                numeroEdicion = 1;
            }

            Console.Write("Periodicidad (Semanal, Mensual, etc.): ");
            string periodicidad = Console.ReadLine() ?? "Mensual";

            return new Revista(id, descripcion, precio, stock, numeroEdicion, periodicidad);
        }

        static Diario CrearDiario(int id, string descripcion, decimal precio, int stock)
        {
            Console.Write("Fecha de publicación (dd/MM/yyyy) o Enter para hoy: ");
            string fechaStr = Console.ReadLine() ?? "";

            DateTime fechaPublicacion;
            if (string.IsNullOrWhiteSpace(fechaStr) || !DateTime.TryParse(fechaStr, out fechaPublicacion))
            {
                fechaPublicacion = DateTime.Today;
            }

            return new Diario(id, descripcion, precio, stock, fechaPublicacion);
        }



        private static void ListarPorTipo()
        {
            Console.WriteLine("=== LISTADO POR TIPO DE PRODUCTOS ===\n");
            Console.WriteLine("1. Libros");
            Console.WriteLine("2. Revistas");
            Console.WriteLine("3. Diarios");
            Console.Write("Selecciona el tipo: ");
            if (!int.TryParse(Console.ReadLine(), out int tipo) || tipo < 1 || tipo > 3)
            {
                Console.WriteLine("Tipo inválido.");
                return;
            }

            IEnumerable<Producto> productosFiltrados = tipo switch
            {
                1 => repositorioProductos.ObtenerPorTipo<Libro>(),
                2 => repositorioProductos.ObtenerPorTipo<Revista>(),
                3 => repositorioProductos.ObtenerPorTipo<Diario>(),
                _ => Enumerable.Empty<Producto>()
            };

            string tipoNombre = tipo switch
            {
                1 => "Libros",
                2 => "Revistas",
                3 => "Diarios",
                _ => ""
            };

            Console.WriteLine($"\n=== {tipoNombre.ToUpper()} ===\n");

            if (!productosFiltrados.Any())
            {
                Console.WriteLine($"No hay {tipoNombre.ToLower()} disponibles.");
                return;
            }

            foreach (var producto in productosFiltrados)
            {
                Console.WriteLine(producto.MostrarDatos());
                Console.WriteLine(new string('-', 50));
            }

            Console.WriteLine($"\nTotal de {tipoNombre.ToLower()}: {productosFiltrados.Count()}");
        }

        private static void ListarTodosLosProductos()
        {
            Console.WriteLine("=== LISTADO COMPLETO DE PRODUCTOS ===\n");

            var productos = repositorioProductos.ObtenerTodos();

            if (!productos.Any())
            {
                Console.WriteLine("No hay productos disponibles.");
                return;
            }

            foreach (var producto in productos)
            {
                Console.WriteLine(producto.MostrarDatos());
                Console.WriteLine(new string('-', 50));
            }

            Console.WriteLine($"\nTotal de productos: {repositorioProductos.ObtenerCantidad()}");
        }
    }
}
