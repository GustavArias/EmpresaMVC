using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.BL.BE
{
    public class FotoBE
    {
        private int fotoID;
        private string fotoURL;
        private EmpleadoBE empleadoBE;

        public int FotoID { get => fotoID; set => fotoID = value; }
        public string FotoURL { get => fotoURL; set => fotoURL = value; }
        public EmpleadoBE EmpleadoBE { get => empleadoBE; set => empleadoBE = value; }
    }
}
