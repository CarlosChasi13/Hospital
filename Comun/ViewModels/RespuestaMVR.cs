using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Comun.ViewModels
{
    public class RespuestaMVR<T>
    {
        public HttpStatusCode codigo { get; set; }
        public T datos { get; set; }
        public List<string> mensajes { get; set; }

        public RespuestaMVR()
        {
            codigo = HttpStatusCode.OK;
            datos = default(T);
            mensajes = new List<string>();
        }

        }
}
