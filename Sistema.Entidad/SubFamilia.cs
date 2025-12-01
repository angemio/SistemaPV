using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Entidad
{
    public class SubFamilia
    {
        public int Codigo { get; set; }
        public string Descripcion { get; set; }
        public int Codigo_fa { get; set; }
        public string Descripcion_fa { get; set; }
        public bool Estado { get; set; }
    }
}