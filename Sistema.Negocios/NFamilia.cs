using System.Data;
using Sistema.Datos;
using Sistema.Entidad;

namespace Sistema.Negocios
{
    public class NFamilia
    {
        public static DataTable Listar(string valor)
        {
            DFamilia datos = new DFamilia();
            return datos.Listar(valor);
        }

        public static string Guardar(int opcion, int codigo, string descripcion)
        {
            DFamilia datos = new DFamilia();
            Familia oFamilia = new Familia
            {
                Codigo = codigo,
                Descripcion = descripcion
            };
            return datos.Guardar(opcion, oFamilia);
        }

        public static string Eliminar(int codigo)
        {
            DFamilia datos = new DFamilia();
            return datos.Eliminar(codigo);
        }

        public static string Existe(string valor)
        {
            DFamilia datos = new DFamilia();
            return datos.Existe(valor);
        }
    }
}