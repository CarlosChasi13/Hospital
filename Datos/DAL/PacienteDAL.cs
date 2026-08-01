using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using Comun.ViewModels;
using Modelo.Modelos;

namespace Datos.DAL
{
    public class PacienteDAL
    {
        public static ListadoPaginadoMVR<PacienteMVR> LeerTodo(int cantidad, int pagina, string textoBusqueda)
        {
            ListadoPaginadoMVR<PacienteMVR> resultado = new ListadoPaginadoMVR<PacienteMVR>();

            using(var db = DbConexion.Create())
            {
                var query = db.Paciente.Where(x => !x.borrado).Select(x => new PacienteMVR
                {
                    id = x.id,
                    cedula = x.cedula,
                    nombre = x.nombre + " " + x.apellidoPaterno + (x.apellidoMaterno !=null ? (" "+ x.apellidoMaterno): (" ")),
                    direccion = x.direccion,
                    celular = x.celular,
                });

                if (String.IsNullOrEmpty(textoBusqueda))
                {
                    query = query.Where(x => x.cedula.Contains(textoBusqueda) || x.nombre.Contains(textoBusqueda));
                }

                resultado.cantidadTotal = query.Count();

                resultado.elemento = query
                    .OrderBy(x => x.id)
                    .Skip(pagina * cantidad)
                    .Take(cantidad)
                    .ToList();
            }

            return resultado;
        }

        public static PacienteMVR LeerUno(long id)
        {
            PacienteMVR item = null;

            using (var db = DbConexion.Create())
            {
                item = db.Paciente.Where(x => !x.borrado && x.id == id).Select(x => new PacienteMVR
                {
                    id = x.id,
                    cedula = x.cedula,
                    nombre = x.nombre,
                    apellidoPaterno = x.apellidoPaterno,
                    apellidoMaterno = x.apellidoMaterno,
                    direccion = x.direccion,
                    celular = x.celular,
                    correoElectronico = x.correoElectronico,
                }).FirstOrDefault();
            }

                return item;
        }


        public static long Crear(Paciente item)
        {
            long id = 0;

            using (var db = DbConexion.Create())
            {
                item.borrado = false;
                db.Paciente.Add(item);
                db.SaveChanges();
                id = item.id;
            }

                return id;
        }

        public static void Actualizar(PacienteMVR item)
        {
            using (var db = DbConexion.Create())
            {
                var itemUpdate = db.Paciente.Find(item.id);
                itemUpdate.cedula = item.cedula;
                itemUpdate.nombre = item.nombre;
                itemUpdate.apellidoPaterno = item.apellidoPaterno;
                itemUpdate.apellidoMaterno = item.apellidoMaterno;
                itemUpdate.celular = item.celular;
                itemUpdate.correoElectronico = item.correoElectronico;
                itemUpdate.direccion = item.direccion;

                db.Entry(itemUpdate).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
        }

        public static void Borrar(List<long> ids)
        {
            using (var db = DbConexion.Create())
            {
                var items = db.Paciente.Where(x => ids.Contains(x.id));

                foreach (var item in items)
                {
                    item.borrado = true;
                    db.Entry(item).State = System.Data.Entity.EntityState.Modified;
                }

                db.SaveChanges();
            }
        }
    }
}
