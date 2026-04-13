using Empresa.BL.BC;
using Empresa.BL.BE;

namespace Empresa.PL.WebApp.Models
{
    public class FotoModel
    {
        FotoBC fotoBC = new FotoBC();
        public int insertar(FotoBE fotoBE)
        {
            return fotoBC.insertar(fotoBE);
        }
        //eliminar
        public bool eliminar(int fotoID)
        {
            return fotoBC.eliminar(fotoID);
        }
        //actualizar
    }
}
