using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaProyFinal.Backend.Dal
{
    public class MonitoreoDall
    {
        public DataTable ObtenerAuditoria()
        {
            using (MySqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();

                string query = "SELECT ID, IDProducto, cambio, anterior, nuevo, usuario, fecha " +
                               "FROM audi_inventario ORDER BY fecha DESC";

                MySqlDataAdapter da = new MySqlDataAdapter(query, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }
    }
}
