using Sistema.Datos;
using Sistema.Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NProducto
    {
       public static DataTable Listar(string valor)
       {
            DProducto datos = new DProducto();
            return datos.Listar(valor);
       }

        // listar puntos de venta

        public static DataTable ListarPuntosVenta(int opcion, int codigo)
        {
            DProducto datos = new DProducto();
            return datos.ListarPuntosVenta(opcion, codigo);
        }

        // registrar o editar
        public static string Guardar(int opcion, Producto producto, DataTable tabla)
        {
           DProducto datos = new DProducto();

           return datos.Guardar(opcion, producto, tabla);
        }

            // desactivar (eliminar)

            public static string Eliminar(int codigo)
            {
                DProducto datos = new DProducto();
                return datos.Eliminar(codigo);
            }

            // determinar si existe

            public static string Existe(string valor)
            {
                DProducto datos = new DProducto();
                return datos.Existe(valor);
            }

        // mostrar imagen de un producto 
        public static byte[] MostrarImagen(int id)
        {
            DProducto datos = new DProducto();
            return datos.MostrarImagen(id);
        }

        // mostrar imagen por defecto 

        public static byte[] MostrarImagenDefecto()
        {
            DProducto datos = new DProducto();
            return datos.MostrarImagenDefecto();
        }


    }
}
