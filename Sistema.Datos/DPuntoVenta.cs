using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using Sistema.Entidad;

namespace Sistema.Datos
{
    public class DPuntoVenta
    {
        //Listar los puntos de venta
        public DataTable Listar(string valor)
        {
            // Para traer la data de una tabla se necesita un
            // objeto de tipo SqlDataReader
            SqlDataReader Resultado;

            //Necesitamos un objeto de tipo DataTable
            // que es lo que C# necesita puede manipular
            DataTable Tabla = new DataTable();

            //Necesitamos un objeto de Tipo SqlConnection
            // para poder conectarse a la base de datos
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                // vamos a traer el string de conexion a la base de datos
                sqlConnection = Conexion.getInstancia().CrearConexion();

                // configurar el comando que vamos a ejecutar en el servidor
                SqlCommand Comando = new SqlCommand("punto_venta_listar",sqlConnection);

                // le debemos indicar que va a ejecutar un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                // como el procedimiento almacenado espera un parametro
                // debemos enviarlo
                Comando.Parameters.Add("@valor",SqlDbType.VarChar).Value = valor;

                // abrimos la conexion a la base de datos
                sqlConnection.Open();
                // ejecutamos el comando
                Resultado = Comando.ExecuteReader();

                // nosotros debemos convertir el SqlDataReader a un DataTable
                // ya que es lo que podemos manipular en C#
                Tabla.Load(Resultado);

                // retornamos la tabla
                return Tabla;

            }
            catch (Exception ex)
            {

                throw ex;
            }

            finally
            {
                //siempre debemos cerrar la conexion a la base de datos
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
                
            }
        } // fin del metodo listar

        // actualizar un punto de venta
        public string Guardar(int opcion, PuntoVenta puntoVenta)
        {
            //variable para almacenar la respuesta que vamos a devolver
            string Respuesta = "";

            //objeto SqlConnection
            SqlConnection sqlConnection = new SqlConnection();
            try
            {
                //obtenemos la cadena de conexion
                sqlConnection = Conexion.getInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("punto_venta_guardar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                //configuramos los parametros
                Comando.Parameters.Add("@opcion", SqlDbType.Int).Value = opcion;
                Comando.Parameters.Add("@codigo", SqlDbType.Int).Value = puntoVenta.Codigo;
                Comando.Parameters.Add("@descripcion", SqlDbType.VarChar).Value = puntoVenta.Descripcion;

                // abrimos la conexion
                sqlConnection.Open ();

                //ejecutamos el comando
                Respuesta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo guardar el registro";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
                throw;
            }

            finally
            {
                //siempre debemos cerrar la conexion a la base de datos
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }

            }

            // retorna la respuesta
            return Respuesta;
        }

        //Eliminar (desactivar) un punto de venta
        public string Eliminar(int codigo)
        {     //variable para almacenar la respuesta que vamos a devolver
            string Respuesta = "";

            //objeto SqlConnection
            SqlConnection sqlConnection = new SqlConnection();
            try
            {
                //obtenemos la cadena de conexion
                sqlConnection = Conexion.getInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("punto_venta_eliminar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                //configuramos los parametros
                
                Comando.Parameters.Add("@codigo", SqlDbType.Int).Value = codigo;
               
                // abrimos la conexion
                sqlConnection.Open();

                //ejecutamos el comando
                Respuesta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo eliminar el registro";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
                throw;
            }

            finally
            {
                //siempre debemos cerrar la conexion a la base de datos
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }

            }

            // retorna la respuesta
            return Respuesta;

        }
        // determinar si un punto de venta existe
        public string Existe(string valor)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.getInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("punto_venta_existe", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;

                // debemos configurar el parametro de salida(@existe)
                SqlParameter existe = new SqlParameter(); // creamos el equivalente en C#
                existe.ParameterName = "@existe"; // debemos indicar a cual parametro de SQLServer vamos a conectarlo
                existe.SqlDbType = SqlDbType.Int; // debemos indicar el tipo de dato
                existe.Direction = ParameterDirection.Output; // le debo decir que el parametro es de salida
                Comando.Parameters.Add(existe); // lo agregamos al comando
                // fin de la configuracion del parametro de salida

                //abrimos la conexion
                sqlConnection.Open();

                //ejecutamos el comando
                Comando.ExecuteNonQuery();

                // de manera automatica, ya nuestro objeto existe tiene el resultado del query
                Respuesta = existe.Value.ToString();

            }
            catch (Exception ex)
            {

               Respuesta = ex.Message;
            }
            finally
            {
                //siempre debemos cerrar la conexion a la base de datos
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }

            }

            // retorna la respuesta
            return Respuesta;
        }

    }
}
