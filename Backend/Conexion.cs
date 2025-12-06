using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace PuntoDeVentaProyFinal.Backend
{
    internal class Conexion
    {
        private static string cadena = "server=127.0.0.1;port=3306;database=panaderia;uid=root;pwd=Root6033;";

        public static MySqlConnection ObtenerConexion()
        {
            MySqlConnection cn = new MySqlConnection(cadena);
            return cn;
        }
    }
}
