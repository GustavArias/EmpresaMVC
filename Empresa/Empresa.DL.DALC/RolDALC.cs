using Empresa.BL.BE;
using System.Data.SqlClient;
using System.Data;

namespace Empresa.DL.DALC
{
    public class RolDALC
    {
        //LISTAR ROLES
        public List<RolBE> listar()
        {
            List<RolBE> roles = null;
            try
            {
                using (SqlConnection con = Conexion.getConexion())
                {
                    string spListar = "spRolListar";
                    SqlCommand cmd = new SqlCommand(spListar, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    roles = new List<RolBE>();
                    while (dr.Read())
                    {
                        RolBE rol = new RolBE();
                        rol.RolID = dr.GetInt32(0);
                        rol.Nombre = dr.GetString(1);
                        rol.Descripcion = dr.GetString(2);
                        roles.Add(rol);
                    }
                    dr.Close();
                    con.Close();
                }
            } catch(Exception e) { }
            return roles;
        }

        public int insertar(RolBE rolBE)
        {
            int idInsertado = 0;
            try
            {
                using (SqlConnection con = Conexion.getConexion())
                {
                    string spInsertar = "spRolInsertar";
                    SqlCommand cmd = new SqlCommand(spInsertar, con);
                    //------datos de entrada
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", rolBE.Nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", rolBE.Descripcion);

                    //dato de salida
                    SqlParameter parametro = new SqlParameter("@RolID", SqlDbType.Int);
                    parametro.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(parametro);

                    cmd.ExecuteNonQuery();
                    idInsertado = (int)cmd.Parameters["@RolID"].Value;
                    con.Close();
                }
            } catch(Exception e) { }
            return idInsertado;
        }
    }
}