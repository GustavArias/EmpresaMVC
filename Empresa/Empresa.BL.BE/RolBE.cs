namespace Empresa.BL.BE
{
    public class RolBE
    {
        private int rolID;
        private string nombre;
        private string descripcion;

        public int RolID { get => rolID; set => rolID = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
    }
}