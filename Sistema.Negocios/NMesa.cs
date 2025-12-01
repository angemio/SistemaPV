using System.Data;
using Sistema.Datos;
using Sistema.Entidad;

namespace Sistema.Negocios
{
    public class NMesa
    {
        public static DataTable Listar(string valor)
        {
            DMesa datos = new DMesa();
            return datos.Listar(valor);
        }

        public static string Guardar(int opcion, int codigo, int codigo_pv, string descripcion)
        {
            DMesa datos = new DMesa();
            Mesa oMesa = new Mesa();
            oMesa.Codigo = codigo;
            oMesa.Codigo_pv = codigo_pv;
            oMesa.Descripcion = descripcion;
            return datos.Guardar(opcion, oMesa);
        }

        public static string Eliminar(int codigo)
        {
            DMesa datos = new DMesa();
            return datos.Eliminar(codigo);
        }

        public static string Existe(string valor)
        {
            DMesa datos = new DMesa();
            return datos.Existe(valor);
        }
    }
}