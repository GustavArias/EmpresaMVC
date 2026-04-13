using Empresa.BL.BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.DL.DALC
{
    public class FotoDALC
    {
        public int insertar(FotoBE fotoBE)
        {
            int idInsertado = 0;
            try
            {
                using (SqlConnection con = Conexion.getConexion())
                {
                    string spInsertar = "spFotoInsertar";
                    SqlCommand cmd = new SqlCommand(spInsertar, con);
                    //------datos de entrada
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FotoURL", fotoBE.FotoURL);
                    cmd.Parameters.AddWithValue("@EmpleadoID", fotoBE.EmpleadoBE.empleadoID);
                    //dato de salida
                    SqlParameter parametro = new SqlParameter("@FotoID", SqlDbType.Int);
                    parametro.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(parametro);
                    cmd.ExecuteNonQuery();
                    idInsertado = (int)cmd.Parameters["@FotoID"].Value;
                    con.Close();
                }
            }
            catch (Exception e) 
            { 
                throw new Exception("Error al insertar foto: " + e.Message); 
            }
            return idInsertado;
        }
        public bool eliminar(int fotoID) {
            bool eliminado = false;

            return eliminado;
        }
    }
}
