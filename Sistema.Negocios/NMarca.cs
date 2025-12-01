using System.Data;
using Sistema.Datos;
using Sistema.Entidad;

namespace Sistema.Negocios
{
    public class NMarca
    {
        public static DataTable Listar(string valor)
        {
            DMarca datos = new DMarca();
            return datos.Listar(valor);
        }

        public static string Guardar(int opcion, int codigo, string descripcion)
        {
            DMarca datos = new DMarca();
            Marca oMarca = new Marca
            {
                Codigo = codigo,
                Descripcion = descripcion
            };
            return datos.Guardar(opcion, oMarca);
        }

        public static string Eliminar(int codigo)
        {
            DMarca datos = new DMarca();
            return datos.Eliminar(codigo);
        }

        public static string Existe(string valor)
        {
            DMarca datos = new DMarca();
            return datos.Existe(valor);
        }
    }
}