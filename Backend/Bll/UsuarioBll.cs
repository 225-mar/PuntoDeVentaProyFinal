using PuntoDeVentaProyFinal.Backend.Dal;
using PuntoDeVentaProyFinal.Backend.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaProyFinal.Backend.Bll
{
    internal class UsuarioBll
    {
        UsuarioDall dal = new UsuarioDall();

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

        public Inicio Login(string usuario, string contraseña)
        {
            DataTable dt = dal.Login(usuario, contraseña);

    if (dt.Rows.Count == 0)
        return null;

    return new Inicio()
    {
        idUsuario = Convert.ToInt32(dt.Rows[0]["IDUsuario"]),
        tipoUsuario = dt.Rows[0]["tipo_usuario"].ToString()
    };
        }

    }
}
