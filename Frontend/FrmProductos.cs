using MySql.Data.MySqlClient;
using PuntoDeVentaProyFinal;
using PuntoDeVentaProyFinal.Backend;
using PuntoDeVentaProyFinal.Backend.Bll;
using PuntoDeVentaProyFinal.Backend.Dal;
using PuntoDeVentaProyFinal.Backend.Models;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;


namespace PuntoDeVentaProyFinal
{
    public partial class FrmProductos : Form
    {
        ProductosBll productosBLL = new ProductosBll();

        // guarda info del usuario
        private string UsuarioActual;
        private int UsuarioID;
        private string TipoUsuario;

        // constructor info del usuario
        public FrmProductos(string usuario, int idUsuario, string tipoUsuario)
        {
            InitializeComponent();
            UsuarioActual = usuario;
            UsuarioID = idUsuario;
            TipoUsuario = tipoUsuario;

            lblEmpleado.Text = "Empleado: " + usuario;
        }
        private void CalcularTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.IsNewRow) continue;

                decimal precio = Convert.ToDecimal(row.Cells["Precio"].Value);
                int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);

                total += precio * cantidad;
            }

            lblTotalVenta.Text = "Total: $" + total.ToString("0.00");
        }


        public FrmProductos()
        {
            InitializeComponent();
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            dataGridView2.Columns.Clear(); // alimina columnas doble 
            // agregar columnas al grid
            dataGridView2.Columns.Add("ID", "ID");
            dataGridView2.Columns.Add("Nombre", "Nombre");
            dataGridView2.Columns.Add("Descripcion", "Descripción");
            dataGridView2.Columns.Add("Precio", "Precio");
            dataGridView2.Columns.Add("Cantidad", "Cantidad");
            // columnas de lectura
            dataGridView2.Columns["ID"].ReadOnly = true;
            dataGridView2.Columns["Nombre"].ReadOnly = true;
            dataGridView2.Columns["Descripcion"].ReadOnly = true;
            dataGridView2.Columns["Precio"].ReadOnly = true;
            dataGridView2.Columns["Cantidad"].ReadOnly = false;
        }

        
        private void AgregarPanAlGrid(string nombrePan)
        {
            try
            {
                Productos p = productosBLL.BuscarProducto(nombrePan);

                if (p != null)
                {
                    // Buscar si el pan  está en el DataGridView
                    foreach (DataGridViewRow row in dataGridView2.Rows)
                    {
                        if (!row.IsNewRow && row.Cells["Nombre"].Value.ToString() == p.Nombre)
                        {
                            // Si ya existe, solo aumentar cantidad
                            int cantidadActual = Convert.ToInt32(row.Cells["Cantidad"].Value);
                            row.Cells["Cantidad"].Value = cantidadActual + 1;

                            CalcularTotal();
                            return; // terminar porque ya se actualizó
                        }
                    }

                    // Si no existe, agregarlo normal
                    dataGridView2.Rows.Add(
                        p.ID,
                        p.Nombre,
                        p.Descripcion,
                        p.Precio,
                        1    
                    );

                    CalcularTotal();
                }
                else
                {
                    MessageBox.Show("No se encontró el pan en la base de datos.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar pan: " + ex.Message);
            }
        }

        //evento que ejecuta cuando termina de una celda
        private void dataGridView2_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView2.Columns["Cantidad"].Index)
            {
                int cantidad;
                // validar que la cantidad sea un numero
                if (!int.TryParse(dataGridView2.Rows[e.RowIndex].Cells["Cantidad"].Value.ToString(), out cantidad) || cantidad <= 0)
                {
                    MessageBox.Show("Cantidad inválida");
                    dataGridView2.Rows[e.RowIndex].Cells["Cantidad"].Value = 1;
                }

                CalcularTotal();  // ACTUALIZA TOTAL AL EDITAR CANTIDAD
            }
        }


        // eventos click de cada producto, representa un pan
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Pan de muerto");
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Cuernito");
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Concha");
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Empanada");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Chilindrina");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Yoyo");
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Polvoron");
        }
        
        private void pictureBox8_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Dona glaseada");
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Dona");
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Trenza");
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Panque");
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            AgregarPanAlGrid("Borrego");
        }

        private void brnRealizarVenta_Click(object sender, EventArgs e)
        {
            if (dataGridView2.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow))
            {
                MessageBox.Show("No hay productos en la venta.");
                return;
            }

            using (MySqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open(); // Abrir conexión
                using (MySqlTransaction transaction = cn.BeginTransaction())
                {
                    try
                    {
                        decimal totalVenta = 0;
                        foreach (DataGridViewRow row in dataGridView2.Rows)
                        {
                            if (row.IsNewRow) continue;
                            decimal precio = Convert.ToDecimal(row.Cells["Precio"].Value);
                            int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                            totalVenta += precio * cantidad;
                        }

                        lblTotalVenta.Text = "Total: $" + totalVenta.ToString("0.00");

                        // INSERTAR VENTA
                        string insertVenta = "INSERT INTO ventas (fecha, total, IDUsuario) VALUES (NOW(), @total, @idUsuario)";
                        long idVenta;
                        using (MySqlCommand cmdVenta = new MySqlCommand(insertVenta, cn, transaction))
                        {
                            cmdVenta.Parameters.AddWithValue("@total", totalVenta);
                            cmdVenta.Parameters.AddWithValue("@idUsuario", UsuarioID);
                            cmdVenta.ExecuteNonQuery();
                            idVenta = cmdVenta.LastInsertedId;
                        }

                        // INSERTAR DETALLES
                        string insertDetalle = "INSERT INTO detalle_venta (IDVenta, IDProducto, cantidad, precio_unitario) VALUES (@venta, @prod, @cant, @precio)";
                        foreach (DataGridViewRow row in dataGridView2.Rows)
                        {
                            if (row.IsNewRow) continue;

                            int idProd = Convert.ToInt32(row.Cells["ID"].Value);
                            decimal precio = Convert.ToDecimal(row.Cells["Precio"].Value);
                            int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);

                            using (MySqlCommand cmdDetalle = new MySqlCommand(insertDetalle, cn, transaction))
                            {
                                cmdDetalle.Parameters.AddWithValue("@venta", idVenta);
                                cmdDetalle.Parameters.AddWithValue("@prod", idProd);
                                cmdDetalle.Parameters.AddWithValue("@cant", cantidad);
                                cmdDetalle.Parameters.AddWithValue("@precio", precio);
                                cmdDetalle.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit(); // Confirmar toda la venta
                        MessageBox.Show("Venta realizada con éxito.");

                        dataGridView2.Rows.Clear();
                        lblTotalVenta.Text = "Total: $0.00";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback(); // Revertir si falla
                        MessageBox.Show("Error al realizar la venta: " + ex.Message);
                    }
                }
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            FrmMenu menu = new FrmMenu(TipoUsuario, UsuarioActual, UsuarioID);
            menu.Show();
            this.Close();
        }

        private void lbFecha_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                // Obtener la fila seleccionada
                DataGridViewRow fila = dataGridView2.SelectedRows[0];
                if (!fila.IsNewRow)
                {
                    dataGridView2.Rows.Remove(fila);
                    CalcularTotal(); // vuelve a calcular el total
                }
            }
            else
            {
                MessageBox.Show("Selecciona un pan para eliminarlo.");
            }

        }
    }
}