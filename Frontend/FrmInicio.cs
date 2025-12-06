using MySql.Data.MySqlClient;
using PuntoDeVentaProyFinal;
using PuntoDeVentaProyFinal.Backend;
using PuntoDeVentaProyFinal.Backend.Bll;
using PuntoDeVentaProyFinal.Backend.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PuntoDeVentaProyFinal.Backend.Bll.UsuarioBll;



namespace PuntoDeVentaProyFinal
{
    public partial class FrmInicio : Form
    {
        UsuarioBll usuarioBLL = new UsuarioBll();
        public FrmInicio()
        {
            InitializeComponent();
        }
        public string GenerarSHA256(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(texto);
                byte[] hash = sha256.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder();

                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCusuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string usuario = txtNusuario.Text.Trim();
            string contraseña = txtCusuario.Text.Trim();

            if (usuario == "" || contraseña == "")
            {
                MessageBox.Show("Por favor, completa todos los campos.",
                                 "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //mandamos llamar metodo dela conexion BD
            string hash = GenerarSHA256(contraseña);

            {
                try
                {
                    Inicio u = usuarioBLL.Login(usuario, hash);

                    if (u != null)
                    {
                        MessageBox.Show("Bienvenid@: " + usuario);

                        // Abrir el menú enviando los datos del usuario
                        FrmMenu menu = new FrmMenu(u.tipoUsuario, usuario, u.idUsuario);
                        this.Hide();
                        menu.Show();
                    }
                    else
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos.",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar: " + ex.Message);
                }
            }

            txtNusuario.Clear();
            txtCusuario.Clear();
        }

        private void FrmInicio_Load(object sender, EventArgs e)
        {

        }
    }
}
