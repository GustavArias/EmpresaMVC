using Empresa.BL.BE;
using Empresa.DL.DALC;

namespace Empresa.BL.BC
{
    public class RolBC
    {
        private RolDALC rolDALC = new RolDALC();
        public List<RolBE> listar()
        {
            return rolDALC.listar();
        }
        public int insertar(RolBE rolBE)
        {
            return rolDALC.insertar(rolBE);
        }
    }
}