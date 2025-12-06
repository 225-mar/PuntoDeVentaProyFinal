using MySql.Data.MySqlClient;
using PuntoDeVentaProyFinal.Backend;
using PuntoDeVentaProyFinal.Backend.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace PuntoDeVentaProyFinal.DAL
{
    public class EmpleadoDAL
    {
        public DataTable Listar()
        {
            using (var cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                MySqlCommand cmd = new MySqlCommand("pConsultarE", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void Insertar(Empleado e)
        {
            using (var cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                MySqlCommand cmd = new MySqlCommand("pInsertarE", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("pnombre", e.Nombre);
                cmd.Parameters.AddWithValue("ppuesto", e.Puesto);
                cmd.Parameters.AddWithValue("psueldo", e.Sueldo);

                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Empleado e)
        {
            using (var cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                MySqlCommand cmd = new MySqlCommand("pActualizarE", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("pIDEmpleado", e.IDEmpleado);
                cmd.Parameters.AddWithValue("pnombre", e.Nombre);
                cmd.Parameters.AddWithValue("ppuesto", e.Puesto);
                cmd.Parameters.AddWithValue("psueldo", e.Sueldo);

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (var cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                MySqlCommand cmd = new MySqlCommand("pEliminarE", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("pIDEmpleado", id);
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Consultar()
        {
            using (var cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                MySqlCommand cmd = new MySqlCommand("pConsultarE", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                return dt;
            }
        }
    }
}