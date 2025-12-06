using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PuntoDeVentaProyFinal;
using Ventas;
using MonitoreoPro;


namespace PuntoDeVentaProyFinal
{
    public partial class FrmMenu : Form
    {

        private string TipoUsuario;
        private string NombreUsuario;
        private int IDUsuario;
        public FrmMenu()
        {
            InitializeComponent();
        }



        public FrmMenu(string tipoUsuario, string nombreUsuario, int idUsuario)
        {
            InitializeComponent();
            TipoUsuario = tipoUsuario;
            NombreUsuario = nombreUsuario;
            IDUsuario = idUsuario;
        }


        private void frmMenu_Load(object sender, EventArgs e)
        {
            lblUsuario.Text = "Usuario: " + NombreUsuario;

            if (TipoUsuario != "admin")
            {
                btnEmpleados.Enabled = false;
                btnReportes.Enabled = false;
                btnMonitoreoP.Enabled = false;
            }
        }

        private void btnCerrarS_Click(object sender, EventArgs e)
        {
            var inicio = Application.OpenForms
                .Cast<Form>()
                .FirstOrDefault(f => f.GetType().Name == "FrmInicio");

            if (inicio != null)
            {
                inicio.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("No se encontró el formulario de inicio (ya fue cerrado).");
                this.Close();
            }
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            FrmProductos prod = new FrmProductos(NombreUsuario, IDUsuario, TipoUsuario);
            prod.Show();
            this.Close();
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            FrmEmpleados prod = new FrmEmpleados(NombreUsuario, IDUsuario, TipoUsuario);
            prod.Show();
            this.Close();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            FrmVentas prod = new FrmVentas(NombreUsuario, IDUsuario, TipoUsuario);
            prod.Show();
            this.Close();
        }

        private void btnMonitoreoP_Click(object sender, EventArgs e)
        {
            FrmMonitoreoP prod = new FrmMonitoreoP(NombreUsuario, IDUsuario, TipoUsuario);
            prod.Show();
            this.Close();
        }
    }
}