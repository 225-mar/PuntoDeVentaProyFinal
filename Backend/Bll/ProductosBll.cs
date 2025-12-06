using PuntoDeVentaProyFinal.Backend.Dal;
using PuntoDeVentaProyFinal.Backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaProyFinal.Backend.Bll
{
    internal class ProductosBll
    {
        private readonly ProductosDall dal = new ProductosDall();

        public Productos BuscarProducto(string nombre)
        {
            return dal.ObtenerProductoPorNombre(nombre);
        }
    }
}
