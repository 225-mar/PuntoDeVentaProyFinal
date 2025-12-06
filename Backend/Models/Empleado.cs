using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PuntoDeVentaProyFinal.Backend.Models;


namespace PuntoDeVentaProyFinal.Backend.Models
{
    public class Empleado
    {
        public int IDEmpleado { get; set; }
        public string Nombre { get; set; }
        public string Puesto { get; set; }
        public decimal Sueldo { get; set; }
    }
}
