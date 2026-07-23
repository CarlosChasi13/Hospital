using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Comun.ViewModels;
using Datos.DAL;
using Modelo.Modelos;

namespace Logica.BLL
{
    internal class IngresoBLL
    {
        public static ListadoPaginadoMVR<IngresoMVR> LeerTodo(int cantidad, int pagina, string textoBusqueda)
        {
            return IngresoDAL.LeerTodo(cantidad, pagina, textoBusqueda);
        }

        public static IngresoMVR LeerUno(long id)
        {
            return IngresoDAL.LeerUno(id);
        }

        public static long Crear(Ingreso item)
        {
            return IngresoDAL.Crear(item);
        }

        public static void Actualizar(IngresoMVR item)
        {
            IngresoDAL.Actualizar(item);
        }

        public static void Borrar(List<long> ids)
        {
            IngresoDAL.Borrar(ids);
        }
    }
}
