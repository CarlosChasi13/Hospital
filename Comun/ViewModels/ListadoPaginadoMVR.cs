using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Comun.ViewModels
{
    public class ListadoPaginadoMVR<T>
    {
        public int cantidadTotal { get; set; }
        public List<T> elemento { get; set; }

        public ListadoPaginadoMVR() { 
            elemento = new List<T>();
            cantidadTotal = 0;
        }
    }
}
