using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PuntoDeVentaProyFinal.Backend.Models;


namespace PuntoDeVentaProyFinal.Backend.Dal
{
    internal class VentasDall
    {
        public List<VentasM> ObtenerVentas()
        {
            List<VentasM> ventas = new List<VentasM>();

            try
            {
                using (MySqlConnection cn = Conexion.ObtenerConexion())
                {
                    cn.Open();

                    string query = @"
                        SELECT dv.IDVenta,
                               i.nombre AS NombreProducto,
                               dv.cantidad AS Unidades,
                               dv.precio_unitario AS Monto,
                               v.fecha
                        FROM detalle_venta dv
                        INNER JOIN inventario i ON dv.IDProducto = i.ID
                        INNER JOIN ventas v ON dv.IDVenta = v.IDVenta
                        ORDER BY v.fecha DESC;
                    ";

                    MySqlCommand cmd = new MySqlCommand(query, cn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ventas.Add(new VentasM()
                            {
                                ID = reader.GetInt32("IDVenta"),
                                Nombre = reader.GetString("NombreProducto"),
                                Unidades = reader.GetInt32("Unidades"),
                                Monto = reader.GetDecimal("Monto"),
                                Fecha = reader.GetDateTime("fecha")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en DAL: " + ex.Message);
            }

            return ventas;
        }

        public List<VentasM> ObtenerVentasPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            List<VentasM> ventas = new List<VentasM>();

            try
            {
                using (MySqlConnection cn = Conexion.ObtenerConexion())
                {
                    cn.Open();

                    string query = @"
                        SELECT dv.IDVenta,
                               i.nombre AS NombreProducto,
                               dv.cantidad AS Unidades,
                               dv.precio_unitario AS Monto,
                               v.fecha
                        FROM detalle_venta dv
                        INNER JOIN inventario i ON dv.IDProducto = i.ID
                        INNER JOIN ventas v ON dv.IDVenta = v.IDVenta
                        WHERE v.fecha BETWEEN @fechaInicio AND @fechaFin
                        ORDER BY v.fecha DESC;
                    ";

                    MySqlCommand cmd = new MySqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                    cmd.Parameters.AddWithValue("@fechaFin", fechaFin);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ventas.Add(new VentasM()
                            {
                                ID = reader.GetInt32("IDVenta"),
                                Nombre = reader.GetString("NombreProducto"),
                                Unidades = reader.GetInt32("Unidades"),
                                Monto = reader.GetDecimal("Monto"),
                                Fecha = reader.GetDateTime("fecha")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en DAL: " + ex.Message);
            }

            return ventas;
        }

    }
}
