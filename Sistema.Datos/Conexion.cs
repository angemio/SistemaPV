using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class Conexion
    {
        //Crear los atributos para la configuracion de la cadena
        //de conexion

        private string Base; //nombre de la base de datos
        private string Servidor; //nombre o direccion del server
        private string Usuario; //usuario para login
        private string Clave; //contrasena para el login
        private bool Seguridad; //indicar el modo de conexion
        private static Conexion Conn = null;

        //creamos un constructor para inicializar los atributos
        private Conexion()
        {
            this.Servidor = "DASHF15\\SQLEXPRESS01";
            this.Base = "bd_sistema_pv";
            this.Usuario = "sa";
            this.Clave = "";
            this.Seguridad = true;
        }
        //vamos a crear un metodo que nos permita construir
        //la cadena o string de conexion
        public SqlConnection CrearConexion()
        {
            //como debemos devolver una cadena de tipo SqlConnection
            //vamos a crear ese objeto para retornarlo
            SqlConnection Cadena = new SqlConnection();

            try
            {
                //a construir la cadena
                Cadena.ConnectionString = "Server=" + this.Servidor + ";Database=" + this.Base + ";";
                if (this.Seguridad)
                {
                    //usamos Trusted Connection
                    Cadena.ConnectionString += "Integrated Security = SSPI";
                }
                else 
                {
                    //usamos Standard Security
                    Cadena.ConnectionString += "User id=" + this.Usuario + ";Password=" + this.Clave;
                }

            }
            catch (Exception ex)
            {

                Cadena = null;
                throw ex;

            }
            return Cadena;
        }
        //Singlenton que nos permita instanciar la clase 1 sola vez

        public static Conexion getInstancia()
        {
            if (Conn == null)
            {
                Conn = new Conexion();
            }
            return Conn;
        }

    }
}
