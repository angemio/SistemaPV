using System.Data;
using Sistema.Datos;
using Sistema.Entidad;

namespace Sistema.Negocios
{
    public class NSubFamilia
    {
        public static DataTable Listar(string valor)
        {
            DSubFamilia datos = new DSubFamilia();
            return datos.Listar(valor);
        }

        public static string Guardar(int opcion, int codigo, int codigoFamilia, string descripcion)
        {
            DSubFamilia datos = new DSubFamilia();
            SubFamilia oSubFamilia = new SubFamilia
            {
                Codigo = codigo,
                Codigo_fa = codigoFamilia,
                Descripcion = descripcion
            };
            return datos.Guardar(opcion, oSubFamilia);
        }

        // desactivar (eliminar)

        public static string Eliminar(int codigo)
        {
            DSubFamilia datos = new DSubFamilia();
            return datos.Eliminar(codigo);
        }

        // determinar si existe

        public static string Existe(string valor)
        {
            DSubFamilia datos = new DSubFamilia();
            return datos.Existe(valor);
        }
    }
}