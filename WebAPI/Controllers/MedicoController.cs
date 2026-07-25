using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Comun.ViewModels;
using Logica.BLL;
using Modelo.Modelos;

namespace WebAPI.Controllers
{
    public class MedicoController : ApiController
    {
        [HttpGet]
        public IHttpActionResult LeerTodo(int cantidad=10, int pagina=0, string textoBusqueda=null)
        {
            var respuesta = new RespuestaMVR<ListadoPaginadoMVR<MedicoVMR>>();

            try
            {
                respuesta.datos = MedicoBLL.LeerTodo(cantidad, pagina, textoBusqueda);
            }
            catch(Exception e)
            {
                respuesta.codigo = HttpStatusCode.InternalServerError;
                respuesta.datos = null;
                respuesta.mensajes.Add(e.Message);
                respuesta.mensajes.Add(e.ToString());
            }
            return Content(respuesta.codigo, respuesta);
        }
/*
        public IHttpActionResult LeerUno(long id)
        {
            var respuesta = new RespuestaMVR<MedicoMVR>(id);
        }

        public IHttpActionResult Crear(Medico item)
        {

        }

        public IHttpActionResult Actualizar(MedicoVMR item)
        {

        }

        public IHttpActionResult Borrar(List<long> ids)
        {

        }*/
    }
}
