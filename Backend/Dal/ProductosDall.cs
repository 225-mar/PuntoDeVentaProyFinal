using MySql.Data.MySqlClient;
using PuntoDeVentaProyFinal.Backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaProyFinal.Backend.Dal
{
    public class ProductosDall
    {
        public Productos ObtenerProductoPorNombre(string nombre)
        {
            Productos producto = null;

            try
            {
                using (MySqlConnection cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    string query = "SELECT * FROM inventario WHERE nombre = @nombre LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                producto = new Productos
                                {
                                    ID = reader.GetInt32("ID"),
                                    Nombre = reader.GetString("nombre"),
                                    Descripcion = reader.GetString("descripcion"),
                                    Precio = reader.GetDecimal("precio")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en DAL: " + ex.Message, ex);
            }

            return producto;
        }
    }
}
