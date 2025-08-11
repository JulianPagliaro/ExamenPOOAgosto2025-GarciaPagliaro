using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPOOAgosto2025Alt.Datos
{
    public interface IArchivo<T>
    {
        void Guardar(string rutaArchivo, List<T> datos);
        List<T> Leer(string rutaArchivo);
    }
}
