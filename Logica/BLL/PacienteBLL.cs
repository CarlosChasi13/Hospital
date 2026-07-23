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
    public class PacienteBLL
    {
        public static ListadoPaginadoMVR<PacienteMVR> LeerTodo(int cantidad, int pagina, string textoBusqueda)
        {

            return PacienteDAL.LeerTodo(cantidad, pagina, textoBusqueda);
        }

        public static PacienteMVR LeerUno(long id)
        {
            return PacienteDAL.LeerUno(id);
        }

        public static long Crear(Paciente item)
        {
            return PacienteDAL.Crear(item);
        }

        public static void Actualizar(PacienteMVR item)
        {
            PacienteDAL.Actualizar(item);
        }

        public static void Borrar(List<long> ids)
        {
            PacienteDAL.Borrar(ids);
        }
    }
}
