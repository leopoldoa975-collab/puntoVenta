using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace puntoVenta
{
    internal class Conexion
    {
        private string cadena =
        "Server=localhost;" +
        "Database=puntoVenta;" +
        "User ID=root;" +
        "Password=;" +
        "Port=3306;" +
        "SslMode=none;";

        public MySqlConnection GetConnector()
        {
            MySqlConnection conexion = new MySqlConnection(cadena);
            conexion.Open();
            return conexion;
        }
    }
}
