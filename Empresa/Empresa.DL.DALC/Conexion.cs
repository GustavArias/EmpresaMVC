using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.DL.DALC
{
    public class Conexion
    {
        private static string cadena =
		 "Server=AREAS\\SQLEXPRESS;Database=EmpresaBD;User Id=sa;Password=sql;TrustServerCertificate=True;";
        public static SqlConnection getConexion()
        {
            SqlConnection conexion = new SqlConnection(cadena);
            conexion.Open();
            return conexion;
        }
    }
}
