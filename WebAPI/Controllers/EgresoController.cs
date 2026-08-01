using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Web.Http;
using System.Web.Http.Cors;
using Comun.ViewModels;
using Logica.BLL;
using Modelo.Modelos;

namespace WebAPI.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods:"*")]
    public class EgresoController : ApiController
    {
        [HttpGet]
        public IHttpActionResult LeerTodo(int cantidad = 10, int pagina = 0, string textoBusqueda = null)
        {
            var respuesta = new RespuestaMVR <ListadoPaginadoMVR<EgresoMVR>>();

            try
            {
                respuesta.datos = EgresoBLL.LeerTodo(cantidad, pagina, textoBusqueda);
            }
            catch (Exception e)
            {
                respuesta.codigo = HttpStatusCode.InternalServerError;
                respuesta.datos = null;
                respuesta.mensajes.Add(e.Message);
                respuesta.mensajes.Add(e.ToString());
            }

            return Content(respuesta.codigo, respuesta);
        }

        [HttpGet]
        public IHttpActionResult LerrUno(long id)
        {
            var respuesta = new RespuestaMVR<EgresoMVR>();

            try
            {
                respuesta.datos = EgresoBLL.LeerUno(id);
            }catch(Exception e)
            {
                respuesta.codigo = HttpStatusCode.InternalServerError;
                respuesta.datos = null;
                respuesta.mensajes.Add(e.Message);
                respuesta.mensajes.Add(e.ToString());
            }

            if (respuesta.datos == null && respuesta.mensajes.Count() == 0)
            {
                respuesta.codigo = HttpStatusCode.NotFound;
                respuesta.mensajes.Add("Egreso no encontrado");
            }

            return Content(respuesta.codigo, respuesta);
        }

        [HttpPost]
        public IHttpActionResult Crer(Egreso item)
        {
            var respuesta = new RespuestaMVR<long?>();

            try
            {
                respuesta.datos = EgresoBLL.Crear(item);
            }catch(Exception e)
            {
                respuesta.codigo = HttpStatusCode.InternalServerError;
                respuesta.datos = null;
                respuesta.mensajes.Add(e.Message);
                respuesta.mensajes.Add(e.ToString());
            }

            return Content(respuesta.codigo, respuesta);
        }

        [HttpPut]
        public IHttpActionResult Actualizar(long id, EgresoMVR item)
        {
            item.id = id;
            var respuesta = new RespuestaMVR<bool>();

            try
            {
                EgresoBLL.Actualizar(item);
                respuesta.datos = true;
            }catch(Exception e)
            {
                respuesta.codigo = HttpStatusCode.InternalServerError;
                respuesta.datos = false;
                respuesta.mensajes.Add(e.Message);
                respuesta.mensajes.Add(e.ToString());
            }
            return Content(respuesta.codigo, respuesta);
        }

        [HttpDelete]
        public IHttpActionResult Eliminar(List<long> ids)
        {
            var respuesta = new RespuestaMVR<bool>();
            try
            {
                EgresoBLL.Borrar(ids);
                respuesta.datos = true;
            }
            catch (Exception e)
            {
                respuesta.codigo = HttpStatusCode.InternalServerError;
                respuesta.datos = false;
                respuesta.mensajes.Add(e.Message);
                respuesta.mensajes.Add(e.ToString());
            }
            
            return Content(respuesta.codigo, respuesta);
        }
    }
}
