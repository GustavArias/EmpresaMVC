using Empresa.BL.BC;
using Empresa.BL.BE;

namespace Empresa.PL.WebApp.Models
{
    public class EmpleadoModel
    {
        //validar que cosa le enviamos al backend!!
        EmpleadoBC empleadoBC = new EmpleadoBC();
        public List<EmpleadoBE> listar()
        {
            return empleadoBC.listar();
        }
        public int insertar(EmpleadoBE empleadoBE)
        {
            return empleadoBC.insertar(empleadoBE);
        }
        public bool eliminar(int empleadoID)
        {
            return empleadoBC.eliminar(empleadoID);
        }
    }
}
