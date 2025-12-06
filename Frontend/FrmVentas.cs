using MySql.Data.MySqlClient;
using PuntoDeVentaProyFinal;
using PuntoDeVentaProyFinal.Backend;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Ventas
{
    public partial class FrmVentas : Form
    {
        //conexion de la bd, mandar llamar metodo
        MySqlConnection cn = Conexion.ObtenerConexion();

        //amacenar las ventas
        List<Venta> listaVentas = new List<Venta>();

        //almacenar info del usuario
        private string UsuarioActual;
        private int UsuarioID;
        private string TipoUsuario;

        //constructor recibe la info del usuario
        public FrmVentas(string usuario, int idUsuario, string tipoUsuario)
        {
            InitializeComponent();
            UsuarioActual = usuario;
            UsuarioID = idUsuario;
            TipoUsuario = tipoUsuario;
            lblUsuario.Text = "Empleado: " + usuario;
        }

        //clase de la venta
        public class Venta
        {
            public int ID { get; set; }
            public string Nombre { get; set; }
            public int Unidades { get; set; }
            public decimal Monto { get; set; }
            public DateTime Fecha { get; set; }
        }

        public FrmVentas()
        {
            InitializeComponent();
            cn.Open();
        }

        //info al cargar el fomulario
        private void FrmVentas_Load(object sender, EventArgs e)
        {
            // Limpiar columnas existentes antes de agregar
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("ID", "ID");
            dataGridView1.Columns.Add("Nombre", "Nombre");
            dataGridView1.Columns.Add("Unidades", "Unidades");
            dataGridView1.Columns.Add("Monto", "Monto");
            dataGridView1.Columns.Add("Fecha", "Fecha");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CargarVentas();
        }

        private void CargarVentas()
        {
            listaVentas.Clear(); //limpiar listas antes de cargar de nuevo

            try
            {
                MySqlConnection cn = Conexion.ObtenerConexion();
                {
                    cn.Open();

                    //consulta la bd y obtine la info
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

                    //ejecuta y lee los resultados
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listaVentas.Add(new Venta()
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

                MostrarVentas(listaVentas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar ventas: " + ex.Message);
            }
        }
        //muestra las ventas en el grid
        private void MostrarVentas(List<Venta> ventas)
        {
            dataGridView1.Rows.Clear();

            foreach (var v in ventas)
            {
                dataGridView1.Rows.Add(
                    v.ID,
                    v.Nombre,
                    v.Unidades,
                    v.Monto,
                    v.Fecha.ToShortDateString()
                );
            }
            DibujarGrafica();
        }

        private void DibujarGrafica()
        {
            chartVentas.Series.Clear();

            Series serie = new Series("Ventas");
            serie.ChartType = SeriesChartType.Column;

            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (fila.Cells["Nombre"].Value != null && fila.Cells["Unidades"].Value != null)
                {
                    string nombre = fila.Cells["Nombre"].Value.ToString();
                    if (int.TryParse(fila.Cells["Unidades"].Value.ToString(), out int unidades))
                    {
                        serie.Points.AddXY(nombre, unidades);
                    }
                }
            }

            chartVentas.Series.Add(serie);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            FrmMenu menu = new FrmMenu(TipoUsuario, UsuarioActual, UsuarioID);
            menu.Show();
            this.Close();
        }
    }
}
