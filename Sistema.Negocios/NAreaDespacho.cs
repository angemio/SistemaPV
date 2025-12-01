using System.Data;
using Sistema.Datos;
using Sistema.Entidad;

namespace Sistema.Negocios
{
    public class NAreaDespacho
    {
        public static DataTable Listar(string valor)
        {
            DAreaDespacho datos = new DAreaDespacho();
            return datos.Listar(valor);
        }

        public static string Guardar(int opcion, int codigo, string descripcion, string impresora)
        {
            DAreaDespacho datos = new DAreaDespacho();
            AreaDespacho oArea = new AreaDespacho
            {
                Codigo = codigo,
                Descripcion = descripcion,
                Impresora = impresora
            };
            return datos.Guardar(opcion, oArea);
        }

        public static string Eliminar(int codigo)
        {
            DAreaDespacho datos = new DAreaDespacho();
            return datos.Eliminar(codigo);
        }

        public static string Existe(string valor)
        {
            DAreaDespacho datos = new DAreaDespacho();
            return datos.Existe(valor);
        }
    }
}