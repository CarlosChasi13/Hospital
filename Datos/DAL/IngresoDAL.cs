using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Comun.ViewModels;
using Modelo.Modelos;

namespace Datos.DAL
{
    internal class IngresoDAL
    {
        public static ListadoPaginadoMVR<IngresoMVR> LeerTodo(int cantidad, int pagina , string textoBusqueda)
        {
            ListadoPaginadoMVR<IngresoMVR> resultado = new ListadoPaginadoMVR<IngresoMVR>();

            using (var db = DbConexion.Create())
            {
                var query = db.Ingreso.Where(x => (!x.borrado)).Select(x => new IngresoMVR
                {
                    id = x.id,
                    fecha = x.fecha,
                    numeroSala = x.numeroSala,
                    numeroCama = x.numeroCama,
                    diagnostico = x.diagnostico,
                    observacion = x.observacion,
                    medicoid = x.medicoid,
                    pacienteid = x.pacienteid,
                });

                if (!string.IsNullOrEmpty(textoBusqueda))
                {
                    query = query.Where(x => x.fecha.Equals(textoBusqueda));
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

        public static IngresoMVR LeerUno(long id)
        {
            IngresoMVR item = null;

            using(var db = DbConexion.Create())
            {
                item = db.Ingreso.Where(x => !x.borrado && x.id == id).Select(x => new IngresoMVR()
                {
                    id = x.id,
                    fecha = x.fecha,
                    numeroSala = x.numeroSala,
                    numeroCama = x.numeroCama,
                    diagnostico = x.diagnostico,
                    observacion = x.observacion,
                    medicoid = x.medicoid,
                    pacienteid = x.pacienteid,
                }).FirstOrDefault();
            }    

            return item;
        }
        public static long Crear(Ingreso item)
        {
            long id = 0;

            using (var db = DbConexion.Create())
            {
                item.borrado = false;
                db.Ingreso.Add(item);
                db.SaveChanges();
                id = item.id;
            }
                return id; 
        }

        public static void Actualizar(IngresoMVR item)
        {
            using (var db = DbConexion.Create())
            {
                var itemUpdate = db.Ingreso.Find(item.id);
                
                itemUpdate.id = item.id;
                itemUpdate.fecha = item.fecha;
                itemUpdate.numeroCama = item.numeroCama;
                itemUpdate.numeroSala = item.numeroSala;
                itemUpdate.observacion = item.observacion;
                itemUpdate.medicoid = item.medicoid;
                itemUpdate.pacienteid = item.pacienteid;

                db.Entry(itemUpdate).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
        }

        public static void Borrar(List<long> ids)
        {
            using (var db = DbConexion.Create()){
                var items = db.Ingreso.Where(x => ids.Contains(x.id));

                foreach(var item in items)
                {
                    item.borrado = true;
                    db.Entry(item).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
            }
        }
    }
}
