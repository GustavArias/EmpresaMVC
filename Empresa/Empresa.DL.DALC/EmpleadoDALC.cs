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
    public class EmpleadoDALC
    {
        public List<EmpleadoBE> listar()
        {
            List<EmpleadoBE> empleados = null;
            using (SqlConnection con = Conexion.getConexion()) {
                string spListar = "spEmpleadoListar";
                SqlCommand cmd = new SqlCommand(spListar, con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();
                empleados = new List<EmpleadoBE>();
                while (dr.Read()) {
                    EmpleadoBE empleado = new EmpleadoBE();
                    empleado.empleadoID = dr.GetInt32(0);
                    empleado.nombres = dr.GetString(1);
                    empleado.apellidos = dr.GetString(2);
                    empleado.dni = dr.GetString(3);
                    empleado.fechaNac = dr.GetDateTime(4);
                    empleado.sueldo = (Double)dr.GetDecimal(5);
                    empleado.correo = dr.GetString(6);                   
                    RolBE rol = new RolBE();
					rol.RolID = dr.GetInt32(7);
					rol.Nombre = dr.GetString(8);
                    empleado.rolBE = rol;

                    FotoBE foto = new FotoBE();
                    foto.FotoURL = dr.GetString(9);
                    foto.EmpleadoBE = empleado;

                    empleado.fotoBE = foto;

                    empleados.Add(empleado);
                }
                dr.Close();
                con.Close();
            }
            return empleados;
        }

        public int insertar(EmpleadoBE empleadoBE)
        {
            int idInsertado = 0;
            try
            {
                using (SqlConnection con = Conexion.getConexion())
                {
                    string spInsertar = "spEmpleadoInsertar";
                    SqlCommand cmd = new SqlCommand(spInsertar, con);
                    //------datos de entrada
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombres", empleadoBE.nombres);
                    cmd.Parameters.AddWithValue("@Apellidos", empleadoBE.apellidos);
                    cmd.Parameters.AddWithValue("@DNI", empleadoBE.dni);
                    cmd.Parameters.AddWithValue("@FechaNac", empleadoBE.fechaNac);
                    cmd.Parameters.AddWithValue("@Sueldo", empleadoBE.sueldo);
                    cmd.Parameters.AddWithValue("@Correo", empleadoBE.correo);
                    cmd.Parameters.AddWithValue("@RolID", empleadoBE.rolBE.RolID);
                    //dato de salida
                    SqlParameter parametro = new SqlParameter("@EmpleadoID", SqlDbType.Int);
                    parametro.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(parametro);

                    cmd.ExecuteNonQuery();
                    idInsertado = (int)cmd.Parameters["@EmpleadoID"].Value;
                    con.Close();
                }
            }
            catch (Exception e) { }
            return idInsertado;
        }

		public EmpleadoBE obtenerPorID(int empleadoID)
		{
			EmpleadoBE empleado = null;

			using (SqlConnection con = Conexion.getConexion())
			{
				SqlCommand cmd = new SqlCommand("spEmpleadoObtenerPorID", con);
				cmd.CommandType = CommandType.StoredProcedure;

				cmd.Parameters.AddWithValue("@EmpleadoID", empleadoID);

				SqlDataReader dr = cmd.ExecuteReader();

				if (dr.Read())
				{
					empleado = new EmpleadoBE();

					empleado.empleadoID = dr.GetInt32(0);
					empleado.nombres = dr.GetString(1);
					empleado.apellidos = dr.GetString(2);
					empleado.dni = dr.GetString(3);
					empleado.fechaNac = dr.GetDateTime(4);
					empleado.sueldo = (double)dr.GetDecimal(5);
					empleado.correo = dr.GetString(6);

					RolBE rol = new RolBE();
					rol.RolID = dr.GetInt32(7);
					rol.Nombre = dr.GetString(8);
					empleado.rolBE = rol;

					FotoBE foto = new FotoBE();
					foto.FotoURL = dr["FotoURL"].ToString();
					foto.EmpleadoBE = empleado;

					empleado.fotoBE = foto;
				}

				dr.Close();
			}

			return empleado;
		}

		public bool eliminar(int empleadoID)
		{
			bool eliminado = false;

			using (SqlConnection con = Conexion.getConexion())
			{
				SqlCommand cmd = new SqlCommand("spEmpleadoEliminar", con);
				cmd.CommandType = CommandType.StoredProcedure;

				cmd.Parameters.AddWithValue("@EmpleadoID", empleadoID);

				int filas = cmd.ExecuteNonQuery();

				if (filas > 0)
					eliminado = true;
			}

			return eliminado;
		}



		/*
        public bool eliminar(int empleadoID)
        {
            bool eliminado = false;
            try
            {
                using (SqlConnection con = Conexion.getConexion())
                {
                    string spEliminar = "spEmpleadoEliminar";
                    SqlCommand cmd = new SqlCommand(spEliminar, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmpleadoID", empleadoID);
                    SqlParameter parameter = new SqlParameter("@Respuesta", SqlDbType.Bit);
                    parameter.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(parameter);
                    cmd.ExecuteNonQuery();
                    eliminado = Convert.ToBoolean(cmd.Parameters["@Respuesta"].Value);
                    //con.Close(); no seria necesario porque se usa el using
                }
            }
            catch (Exception e) { }
            return eliminado;
        }
        */
	}
}
