using Sistema.Entidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Sistema.Datos
{
    public class DProducto
    {
        // listar los registros
        public DataTable Listar(string valor)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();
            try
            {
                sqlConnection = Conexion.getInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("producto_listar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;
                sqlConnection.Open();
                Resultado = Comando.ExecuteReader();
                Tabla.Load(Resultado);
                return Tabla;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open) sqlConnection.Close();
            }
        }

        public string Guardar(int opcion, Producto producto, DataTable tabla)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();
            try
            {
                sqlConnection = Conexion.getInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("producto_guardar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@opcion", SqlDbType.Int).Value = opcion;
                Comando.Parameters.Add("@codigo", SqlDbType.Int).Value = producto.Codigo;
                Comando.Parameters.Add("@descripcion", SqlDbType.VarChar).Value = producto.Descripcion;
                Comando.Parameters.Add("@codigo_ma", SqlDbType.Int).Value = producto.CodigoMarca;
                Comando.Parameters.Add("@codigo_um", SqlDbType.Int).Value = producto.CodigoUnidadMedida;
                Comando.Parameters.Add("@codigo_sf", SqlDbType.Int).Value = producto.CodigoSubFamilia;
                Comando.Parameters.Add("@codigo_ad", SqlDbType.Int).Value = producto.CodigoAreaDespacho;
                Comando.Parameters.Add("@precio", SqlDbType.Decimal).Value = producto.PrecioUnitario;
                Comando.Parameters.Add("@observacion", SqlDbType.VarChar).Value = producto.Observacion;
                Comando.Parameters.Add("@imagen", SqlDbType.Image).Value = producto.Imagen;
                Comando.Parameters.Add("@tipoProductoVentaOK", SqlDbType.Structured).Value = tabla;

                sqlConnection.Open();
                Respuesta = Comando.ExecuteNonQuery() >= 1 ? "OK" : "No se pudo guardar el registro";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open) sqlConnection.Close();
            }
            return Respuesta;
        }

        public string Eliminar(int codigo)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();
            try
            {
                sqlConnection = Conexion.getInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("producto_eliminar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@codigo", SqlDbType.Int).Value = codigo;
                sqlConnection.Open();
                Respuesta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo eliminar el registro";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open) sqlConnection.Close();
            }
            return Respuesta;
        }

        // determinar si un registro existe
        public string Existe(string valor)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();
            try
            {
                sqlConnection = Conexion.getInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("producto_existe", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;
                SqlParameter existe = new SqlParameter("@existe", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                Comando.Parameters.Add(existe);
                sqlConnection.Open();
                Comando.ExecuteNonQuery();
                Respuesta = Convert.ToString(existe.Value);
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open) sqlConnection.Close();
            }
            return Respuesta;
        }

        // obtener la imagen de un producto

        public byte[] MostrarImagen(int id)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();
            Byte[] Imagen = new byte[0];

            try
            {
                sqlConnection = Conexion.getInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("producto_imagen_listar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@codigo", SqlDbType.Int).Value = id;
                sqlConnection.Open();
                Resultado = Comando.ExecuteReader();
                Tabla.Load(Resultado);
                Imagen = Tabla.Rows[0][0] as byte[];
                return Imagen;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open) sqlConnection.Close();
            }
        }

        // obtener la imagen por defecto para un producto
        public byte[] MostrarImagenDefecto()
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();
            Byte[] Imagen = new byte[0];

            try
            {
                sqlConnection = Conexion.getInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("producto_imagen_defecto_listar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                sqlConnection.Open();
                Resultado = Comando.ExecuteReader();
                Tabla.Load(Resultado);
                Imagen = Tabla.Rows[0][0] as byte[];
                return Imagen;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open) sqlConnection.Close();
            }
        }
        // listar los puntos de venta

        public DataTable ListarPuntosVenta(int opcion, int codigo)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();
            try
            {
                sqlConnection = Conexion.getInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("puntos_ventas_listar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@opcion", SqlDbType.Int).Value = opcion;
                Comando.Parameters.Add("@codigo_pr", SqlDbType.Int).Value = codigo;
                sqlConnection.Open();
                Resultado = Comando.ExecuteReader();
                Tabla.Load(Resultado);
                return Tabla;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open) sqlConnection.Close();
            }
        }

    }
}
