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
    public class EgresoBLL
    {
        public static ListadoPaginadoMVR<EgresoMVR> LeerTodo(int cantidad, int pagina, string textoBusqueda)
        {
            return EgresoDAL.LeerTodo(cantidad, pagina, textoBusqueda);
        }

        public static EgresoMVR LeerUno(long id)
        {
            return EgresoDAL.LeerUno(id);
        }

        public static long Crear(Egreso item) {
            return EgresoDAL.Crear(item);
        }

        public static void Actualizar(EgresoMVR item)
        {
            EgresoDAL.Actulizar(item);
        }

        public static void Borrar(List<long> ids)
        {
            EgresoDAL.Borrar(ids);
        }
    }
}
