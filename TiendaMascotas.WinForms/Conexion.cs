using MySql.Data.MySqlClient;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace TiendaMascotas.WinForms
{
    internal class Conexion
    {
        private MySqlConnection conexion;
        private string server = "localhost";
        private string database = "conexion";
        private string user = "root";
        private string password = "";
        private string cadenaConexion;

      
        public Conexion () {

            cadenaConexion = "Database" + database + 
                "; DataSource" + server + 
                "; user id= " + user +
                "; password=" + password +

                Public MySqlConnection getConexion ()
                { 
                if (conexion == null) {
                    conexion = new MySqlConnection (cadenaConexion);
                    conexion.Open ();

                    return conexion;
            }
        }
}
