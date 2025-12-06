using MySql.Data.MySqlClient;
using PuntoDeVentaProyFinal;
using PuntoDeVentaProyFinal.Backend;
using PuntoDeVentaProyFinal.Backend.Bll;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonitoreoPro
{
    public partial class FrmMonitoreoP : Form
    {
        private string UsuarioActual;
        private int UsuarioID;
        private string TipoUsuario;

        MonitoreoBll monitoreoBll = new MonitoreoBll();

        public FrmMonitoreoP()
        {
            InitializeComponent();
        } 
        public FrmMonitoreoP(string usuario, int idUsuario, string tipoUsuario)
        {
            InitializeComponent();
            UsuarioActual = usuario;
            UsuarioID = idUsuario;
            TipoUsuario = tipoUsuario;

            lblUsuario.Text = "Empleado: " + usuario;
        }

        private void MonitoreoP_Load(object sender, EventArgs e)
        {
            CargarAuditoria();
        }

        private void CargarAuditoria()
        {
            try
            {
                DataTable dt = monitoreoBll.CargarAuditoria();

                dataGridView1.Columns.Clear();
                dataGridView1.DataSource = null;

                dataGridView1.DataSource = dt;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.AutoGenerateColumns = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar auditoría: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLimpiarE_Click(object sender, EventArgs e)
        {
            FrmMenu menu = new FrmMenu(TipoUsuario, UsuarioActual, UsuarioID);
            menu.Show();
            this.Close();
        }
    }
}
