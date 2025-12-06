using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaProyFinal.Backend.Models
{
    public class VentasM
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public int Unidades { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
    }
}
