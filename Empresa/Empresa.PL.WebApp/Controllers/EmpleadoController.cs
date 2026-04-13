using Empresa.BL.BC;
using Empresa.BL.BE;
using Empresa.PL.WebApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.IO;


namespace Empresa.PL.WebApp.Controllers
{
    public class EmpleadoController : Controller
    {
        EmpleadoModel empleadoModel;
        RolModel rolModel;
        
        public IActionResult Lista()
        {
            empleadoModel = new EmpleadoModel();
            var lista = empleadoModel.listar();
            return View(lista);
        }

        public IActionResult Registro()
        {
            rolModel = new RolModel();
            var listaRoles = rolModel.listar();
            return View(listaRoles);
        }

        public IActionResult InsertarEmpleado(string nombres,
            string apellidos, string dni, DateTime fechanac,
            double sueldo, string correo, int rolID, IFormFile foto)
        {
            empleadoModel = new EmpleadoModel();
            EmpleadoBE empleadoBE = new EmpleadoBE();
            empleadoBE.nombres = nombres;
            empleadoBE.apellidos = apellidos;
            empleadoBE.dni = dni;
            empleadoBE.fechaNac = fechanac;
            empleadoBE.sueldo = sueldo;
            empleadoBE.correo = correo;
            RolBE rol = new RolBE();
            rol.RolID = rolID;
            empleadoBE.rolBE = rol;
            try
            {
                var idinsertado = empleadoModel.insertar(empleadoBE);
                empleadoBE.empleadoID = idinsertado;
                //****GUARDADO DE FOTO EN EL SERVIDOR COMO ARCHIVO***
                string nombreFoto = "";
                string extensionArchivo = "";
                if (foto != null && foto.Length > 0)
                {//obtener datos del archivo
                 //nombre de la foto
                    nombreFoto = foto.FileName;
                    extensionArchivo = Path.GetExtension(nombreFoto);
                    //ruta de la foto
                    string ruta =
                        Path.Combine(Directory.GetCurrentDirectory(),
                                     "wwwroot/imagenes", empleadoBE.dni + extensionArchivo);


                    using (var fs = new FileStream(ruta, FileMode.Create))
                    {
                        foto.CopyTo(fs);
                    }
                    //------insertar foto en la tabla------
                    FotoModel fotoModel = new FotoModel();
                    FotoBE fotoBE = new FotoBE();

                    fotoBE.FotoURL = "/imagenes/" + empleadoBE.dni + extensionArchivo;
                    fotoBE.EmpleadoBE = empleadoBE;
                    fotoModel.insertar(fotoBE);
                    //------insertar foto tabla------
                }
                //****GUARDADO DE FOTO EN EL SERVIDOR COMO ARCHIVO***
                TempData["mensaje"] = "Empleado registrado correctamente";
                return RedirectToAction("Lista");
            }
            catch (Exception ex)
            {
                TempData["error"] = "Empleado no se pudo registrar" + ex.Message;
                return RedirectToAction("Registro");
            }

        }
		public IActionResult eliminar(int empleadoID)
		{
			try
			{
                // 🔹 Primero obtener la foto para eliminar archivo
                EmpleadoBC empleadobc = new EmpleadoBC();
                var empleado = empleadobc.obtenerPorID(empleadoID);

                if (empleado.fotoBE != null)
				{
					string ruta = Path.Combine(
						Directory.GetCurrentDirectory(),
						"wwwroot",
						empleado.fotoBE.FotoURL.TrimStart('/')
					);

					if (System.IO.File.Exists(ruta))
					{
						System.IO.File.Delete(ruta);
					}
				}

				// 🔹 Luego eliminar en BD
				bool eliminado = empleadobc.eliminar(empleadoID);

				TempData["mensaje"] = eliminado
					? "Empleado eliminado correctamente"
					: "No se pudo eliminar";

				return RedirectToAction("Lista");
			}
			catch (Exception ex)
			{
				TempData["error"] = "Error: " + ex.Message;
				return RedirectToAction("Lista");
			}
		}


		/*
        public IActionResult eliminar(int empleadoID)
        {
            //PRIMERO BORRAR FOTO RELACIONADA CO EL EMPLEADO
            FotoModel fotoModel = new FotoModel();
            fotoModel.eliminar(empleadoID);
            
            empleadoModel = new EmpleadoModel();
            var eliminado = empleadoModel.eliminar(empleadoID);
            if (eliminado)//si elimina muestre un mensaje JS en pantalla
                TempData["mensaje"] = "Empleado eliminado correctamente";
            else
                TempData["error"] = "No existe el empleado";
            return RedirectToAction("Lista");
        }        
         */
	}
}
