using Empresa.BL.BE;
using Empresa.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.BL.BC
{
    public class FotoBC
    {
        FotoDALC fotoDALC = new FotoDALC();
        public int insertar(FotoBE fotoBE)
        {
            return fotoDALC.insertar(fotoBE);
        }
        public bool eliminar(int fotoID)
        {
            return fotoDALC.eliminar(fotoID);
        }
    }
}
