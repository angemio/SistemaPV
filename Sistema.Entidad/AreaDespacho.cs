using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Entidad
{
    public class AreaDespacho
    {
        public int Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Impresora { get; set; }
        public bool Estado { get; set; }
    }
}