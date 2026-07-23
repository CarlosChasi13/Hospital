using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Comun.ViewModels;
using Modelo.Modelos;

namespace Datos.DAL
{
    internal class EgresoDAL
    {
        public static ListadoPaginadoMVR<EgresoMVR> LeerTodo(int cantidad, int pagina, string textoBusqueda)
        {
            ListadoPaginadoMVR<EgresoMVR> resultado = new ListadoPaginadoMVR<EgresoMVR>();

            using (var db = DbConexion.Create())
            {
                var query = db.Egreso.Where(x => !x.borrado).Select(x => new EgresoMVR
                {
                    id = x.id,
                    fecha = x.fecha,
                    tratamiento = x.tratamiento,
                    monto = x.monto,
                    medicoid = x.medicoid,
                    pacienteid = x.pacienteid,
                });

                if (String.IsNullOrEmpty(textoBusqueda))
                {
                    query = query.Where(x => x.fecha.ToString().Contains(textoBusqueda));
                }

                resultado.cantidadTotal = query.Count();

                resultado.elemento = query
                    .OrderBy(x=> x.id)
                    .Skip(pagina*cantidad)
                    .Take(cantidad)
                    .ToList();
            }
                return resultado;
        }

        public static EgresoMVR LeerUno(long id)
        {
            EgresoMVR item = null;

            using (var db = DbConexion.Create())
            {
                item = db.Egreso.Where(x => !x.borrado && x.id == id).Select(x => new EgresoMVR
                {
                    id = x.id,
                    fecha = x.fecha,
                    tratamiento = x.tratamiento,
                    monto = x.monto,
                    medicoid = x.medicoid,
                    pacienteid = x.pacienteid,
                }).FirstOrDefault();
            }

                return item;
        }

        public static long Crear(Egreso item)
        {
            long id = 0;

            using (var db = DbConexion.Create())
            {
                item.borrado = false;
                db.Egreso.Add(item);
                db.SaveChanges();
                id = item.id;
            }

                return id;
        }

        public static void Actulizar(EgresoMVR item)
        {
            using (var db = DbConexion.Create())
            {
                var itemUpdate = db.Egreso.Find(item.id);
                itemUpdate.fecha = item.fecha;
                itemUpdate.tratamiento = item.tratamiento;
                itemUpdate.monto = item.monto;
                itemUpdate.medicoid = item.medicoid;
                itemUpdate.pacienteid = item.pacienteid;

                db.Entry(itemUpdate).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }

        }

        public static void Borrar(List<long> ids)
        {
            using (var db = DbConexion.Create())
            {
                var items = db.Egreso.Where(x => ids.Contains(x.id));

                foreach(var item in items)
                {
                    item.borrado = true;
                    db.Entry(item).State = System.Data.Entity.EntityState.Modified;
                }
                db.SaveChanges();
            }
        }
    }
}
