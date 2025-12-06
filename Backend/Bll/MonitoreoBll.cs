using PuntoDeVentaProyFinal.Backend.Dal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaProyFinal.Backend.Bll
{
    internal class MonitoreoBll
    {
        private MonitoreoDall dal = new MonitoreoDall();

        public DataTable CargarAuditoria()
        {
            return dal.ObtenerAuditoria();
        }
    }
}
