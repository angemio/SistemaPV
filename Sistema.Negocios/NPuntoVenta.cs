using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sistema.Datos;
using Sistema.Entidad;

namespace Sistema.Negocios
{
    public class NPuntoVenta
    {
        // listar los puntos de ventas
        public static DataTable Listar(string valor)
        {
            // instanciar la capa de datos
            DPuntoVenta datos = new DPuntoVenta();
            return datos.Listar(valor);
        }
        // insertar o guardar un punto de venta

        public static string Guardar(int opcion, int codigo, string descripcion)
        {
            // instanciamos la capa de datos
            DPuntoVenta datos = new DPuntoVenta();

            //como la capa de datos requiere un objeto DPuntoVenta, lo creamos
            PuntoVenta objeto = new PuntoVenta();

            //debemos inicializar los atributos de este objeto
            objeto.Codigo = codigo;
            objeto.Descripcion = descripcion;

            //ahora lo mandamos a guardar/actualizar
             return datos.Guardar(opcion, objeto);

        }

        //eliminar un punto de venta
        public static string Eliminar(int codigo)
        {
            DPuntoVenta datos = new DPuntoVenta();
            return datos.Eliminar(codigo);
        }

        // determinar si un punto de ventas existe

        public static string Existe(string valor)
        {
            DPuntoVenta datos = new DPuntoVenta();
            return datos.Existe(valor);
        }
    }
}
