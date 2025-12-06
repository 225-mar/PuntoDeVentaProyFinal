using PuntoDeVentaProyFinal.Backend.Dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PuntoDeVentaProyFinal.Backend.Models;


namespace PuntoDeVentaProyFinal.Backend.Bll
{
    public class VentasBll
    {
        private VentasDall dal = new VentasDall();

        public List<VentasM> ObtenerVentas()
        {
            return dal.ObtenerVentas();
        }

        public List<VentasM> ObtenerVentasPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            return dal.ObtenerVentasPorFecha(fechaInicio, fechaFin);
        }
    }
}
