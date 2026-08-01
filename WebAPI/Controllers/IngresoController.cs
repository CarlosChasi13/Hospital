using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;
using Comun.ViewModels;
using Logica.BLL;
using Modelo.Modelos;

namespace WebAPI.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class IngresoController : ApiController
    {
        
        [HttpGet]
        public IHttpActionResult LeerTodo(int cantidad=10, int pagina=0, string textoBusqueda="")
        {
            var respuesta = new RespuestaMVR<ListadoPaginadoMVR<IngresoMVR>>();

            try
            {
                respuesta.datos = IngresoBLL.LeerTodo(cantidad, pagina, textoBusqueda);
            }catch (Exception e)
            {
                respuesta.codigo = HttpStatusCode.InternalServerError;
                respuesta.datos = null;
                respuesta.mensajes.Add(e.Message);
                respuesta.mensajes.Add(e.ToString());
            }
            return Content(respuesta.codigo, respuesta);
        }

        [HttpGet]
        public IHttpActionResult LeerUno(long id)
        {
            var respuesta = new RespuestaMVR<IngresoMVR>();

            try
            {
                respuesta.datos = IngresoBLL.LeerUno(id);
            }catch(Exception e)
            {
                respuesta.codigo = HttpStatusCode.InternalServerError;
                respuesta.datos = null;
                respuesta.mensajes.Add(e.Message);
                respuesta.mensajes.Add(e.ToString());
            }

            if(respuesta.datos == null && respuesta.mensajes.Count() == 0)
            {
                respuesta.codigo = HttpStatusCode.NotFound;
                respuesta.mensajes.Add("Ingreso no encontrado");
            }
            return Content(respuesta.codigo,respuesta);
        }
        [HttpPost]
        public IHttpActionResult Crear(Ingreso item)
        {
            var respuesta = new RespuestaMVR<long?>();

            try
            {
                respuesta.datos = IngresoBLL.Crear(item);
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
        public IHttpActionResult Actualizar(long id, IngresoMVR item)
        {
            item.id = id;
            var respuesta = new RespuestaMVR<bool>();

            try
            {
                IngresoBLL.Actualizar(item);
                respuesta.datos = true;
            }
            catch(Exception e)
            {
                respuesta.codigo = HttpStatusCode.InternalServerError;
                respuesta.datos = false;
                respuesta.mensajes.Add(e.Message);
                respuesta.mensajes.Add(e.ToString());
            }
            
            return Content(respuesta.codigo, respuesta);
        }

        [HttpDelete]
        public IHttpActionResult Borrar(List<long> ids)
        {
            var respuesta = new RespuestaMVR<bool>();

            try
            {
                IngresoBLL.Borrar(ids);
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
    }
}
