using Empresa.BL.BC;
using Empresa.BL.BE;

namespace Empresa.PL.WebApp.Models
{
    public class RolModel
    {
        RolBC rolBC = new RolBC();
        public List<RolBE> listar()
        {
            return rolBC.listar();
        }
    }
}
