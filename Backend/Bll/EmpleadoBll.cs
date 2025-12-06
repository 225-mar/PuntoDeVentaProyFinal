using PuntoDeVentaProyFinal.Backend.Models;
using PuntoDeVentaProyFinal.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaProyFinal.Backend.Bll
{
    internal class EmpleadoBll
    {
        private EmpleadoDAL empleadoDAL = new EmpleadoDAL();

        // Cargar empleados en tabla
        public DataTable Listar()
        {
            return empleadoDAL.Listar();
        }

        // Insertar desde los datos del formulario
        public void Insertar(string nombre, string puesto, decimal sueldo)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("Ingrese el nombre");

            if (string.IsNullOrWhiteSpace(puesto))
                throw new Exception("Ingrese el puesto");

            if (sueldo <= 0)
                throw new Exception("El sueldo debe ser mayor a 0");

            // Crear objeto
            Empleado e = new Empleado
            {
                Nombre = nombre,
                Puesto = puesto,
                Sueldo = sueldo
            };

            empleadoDAL.Insertar(e);
        }

        // Actualizar
        public void Actualizar(int id, string nombre, string puesto, decimal sueldo)
        {
            if (id <= 0)
                throw new Exception("ID no válido.");

            Empleado e = new Empleado
            {
                IDEmpleado = id,
                Nombre = nombre,
                Puesto = puesto,
                Sueldo = sueldo
            };

            empleadoDAL.Actualizar(e);
        }

        // Eliminar
        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new Exception("Seleccione un empleado.");

            empleadoDAL.Eliminar(id);
        }
    }
}
