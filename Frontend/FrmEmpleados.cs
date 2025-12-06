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



namespace PuntoDeVentaProyFinal
{
    public partial class FrmEmpleados : Form
    {
       

        private string UsuarioActual;
        private int UsuarioID;
        private string TipoUsuario;  

        public FrmEmpleados(string usuario, int idUsuario, string tipoUsuario)
        {
            InitializeComponent();
            CargarEmpleados();
            UsuarioActual = usuario;
            UsuarioID = idUsuario;
            TipoUsuario = tipoUsuario;

            lblUsuario.Text = "Empleado: " + usuario;
        }
        public FrmEmpleados()
        {
            InitializeComponent();
            CargarEmpleados();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void CargarEmpleados()
        {
            MySqlConnection cn = Conexion.ObtenerConexion();

            {
                try
                {
                    cn.Open();
                    MySqlCommand cmd = new MySqlCommand("pConsultarE", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvEmpleados.Columns.Clear();          // Limpiar columnas anteriores
                    dgvEmpleados.AutoGenerateColumns = true; // Si quieres que se generen automáticamente
                    dgvEmpleados.DataSource = dt;
                    dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error cargando empleados: " + ex.Message);
                }
            }
        }

        private void dgvEmpleados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtIDE.Text = dgvEmpleados.Rows[e.RowIndex].Cells["IDEmpleado"].Value.ToString();
                txtNombreE.Text = dgvEmpleados.Rows[e.RowIndex].Cells["nombre"].Value.ToString();
                txtPuestoE.Text = dgvEmpleados.Rows[e.RowIndex].Cells["puesto"].Value.ToString();
                txtSueldoE.Text = dgvEmpleados.Rows[e.RowIndex].Cells["sueldo"].Value.ToString();
            }
        }

        private void txtIDE_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombreE_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAgregarE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreE.Text) ||
         string.IsNullOrWhiteSpace(txtPuestoE.Text) ||
         string.IsNullOrWhiteSpace(txtSueldoE.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }
            MySqlConnection cn = Conexion.ObtenerConexion();

            {
                try
                {
                    cn.Open();
                    MySqlCommand cmd = new MySqlCommand("pInsertarE", cn); // Procedimiento correcto para agregar
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("pnombre", txtNombreE.Text);
                    cmd.Parameters.AddWithValue("ppuesto", txtPuestoE.Text);
                    cmd.Parameters.AddWithValue("psueldo", Convert.ToDecimal(txtSueldoE.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Empleado insertado correctamente.");
                    CargarEmpleados();
                    btnLimpiarE.PerformClick(); // Limpia los campos automáticamente
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error insertando empleado: " + ex.Message);
                }
            }
        }

        private void btnEditarE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIDE.Text))
            {
                MessageBox.Show("Seleccione un empleado para actualizar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreE.Text) ||
                string.IsNullOrWhiteSpace(txtPuestoE.Text) ||
                string.IsNullOrWhiteSpace(txtSueldoE.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }

            MySqlConnection cn = Conexion.ObtenerConexion();

            {
                try
                {
                    cn.Open();
                    MySqlCommand cmd = new MySqlCommand("pActualizarE", cn); // Procedimiento correcto para editar
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("pIDEmpleado", Convert.ToInt32(txtIDE.Text));
                    cmd.Parameters.AddWithValue("pnombre", txtNombreE.Text);
                    cmd.Parameters.AddWithValue("ppuesto", txtPuestoE.Text);
                    cmd.Parameters.AddWithValue("psueldo", Convert.ToDecimal(txtSueldoE.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Empleado actualizado correctamente.");
                    CargarEmpleados();
                    btnLimpiarE.PerformClick(); // Limpia los campos automáticamente
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error actualizando empleado: " + ex.Message);
                }
            }
        }

        private void btnEliminarE_Click(object sender, EventArgs e)
        {
            MySqlConnection cn = Conexion.ObtenerConexion();

            {
                try
                {
                    cn.Open();
                    MySqlCommand cmd = new MySqlCommand("pEliminarE", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("pIDEmpleado", Convert.ToInt32(txtIDE.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Empleado eliminado correctamente.");
                    CargarEmpleados();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error eliminando empleado: " + ex.Message);
                }
            }
        }

        private void FrmEmpleados_Load(object sender, EventArgs e)
        {

        }

        private void btnLimpiarE_Click(object sender, EventArgs e)
        {
            txtIDE.Clear();
            txtNombreE.Clear();
            txtPuestoE.Clear();
            txtSueldoE.Clear();

            txtNombreE.Focus();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            FrmMenu menu = new FrmMenu(TipoUsuario, UsuarioActual, UsuarioID);
            menu.Show();
            this.Close();
        }
    }
}
