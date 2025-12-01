using System.Data;
using Sistema.Datos;
using Sistema.Entidad;

namespace Sistema.Negocios
{
    public class NUnidadMedida
    {
        public static DataTable Listar(string valor)
        {
            DUnidadMedida datos = new DUnidadMedida();
            return datos.Listar(valor);
        }

        public static string Guardar(int opcion, int codigo, string descripcion)
        {
            DUnidadMedida datos = new DUnidadMedida();
            UnidadMedida oUnidad = new UnidadMedida
            {
                Codigo = codigo,
                Descripcion = descripcion
            };
            return datos.Guardar(opcion, oUnidad);
        }

        public static string Eliminar(int codigo)
        {
            DUnidadMedida datos = new DUnidadMedida();
            return datos.Eliminar(codigo);
        }

        public static string Existe(string valor)
        {
            DUnidadMedida datos = new DUnidadMedida();
            return datos.Existe(valor);
        }
    }
}