using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPOOAgosto2025Alt.Datos
{
    public interface IRepositorio<T>
    {
        IEnumerable<T> ObtenerTodos();
        T? ObtenerPorId(int id);
        int ObtenerCantidad();
        bool Agregar(T entidad);
        bool Borrar(T entidad);
        bool Actualizar(T entidad);
    }
}
