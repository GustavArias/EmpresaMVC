using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.BL.BE
{
    public class EmpleadoBE
    {
        public int empleadoID { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set;}
        public string dni { get; set; }
        public DateTime fechaNac { get; set; }
        public double sueldo { get; set; }
        public string correo { get; set; }
        public RolBE rolBE { get; set; }

        //NO AFECTA SI TENGO MÁS ATRIBUTOS DE LOS QUE TIENE LA TABLA COMO COLUMNAS
        public FotoBE fotoBE { get; set; }
        //esto me sirve para listar un empleado o varios con foto
    }
}
