using Empresa.BL.BE;
using Empresa.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.BL.BC
{
    public class EmpleadoBC
    {
        private EmpleadoDALC empleadoDALC = new EmpleadoDALC();
        public List<EmpleadoBE> listar()
        {
            return empleadoDALC.listar();
        }
        public int insertar(EmpleadoBE empleadoBE)
        {
            return empleadoDALC.insertar(empleadoBE);
        }
		public bool eliminar(int empleadoID)
		{
			EmpleadoDALC dalc = new EmpleadoDALC();
			return dalc.eliminar(empleadoID);
		}
		public EmpleadoBE obtenerPorID(int empleadoID)
		{
			EmpleadoDALC dalc = new EmpleadoDALC();
			return dalc.obtenerPorID(empleadoID);
		}
	}
}
