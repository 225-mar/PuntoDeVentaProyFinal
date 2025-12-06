using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaProyFinal.Backend.Dal
{
    internal class UsuarioDall
    {
        public DataTable Login(string usuario, string passwordHash)
        {
            using (var cn = Conexion.ObtenerConexion())
            {
                cn.Open();

                string query = "SELECT IDUsuario, tipo_usuario FROM usuarios " +
                               "WHERE usuario = @usuario AND password_hash = @pass";

                MySqlCommand cmd = new MySqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@pass", passwordHash);

                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                return dt;
            }
        }
    }
}
