using Microsoft.AspNetCore.Mvc;

namespace Empresa.PL.WebApp.Controllers
{
    public class EmpresaController : Controller
    {
        public IActionResult Index()
        {//vista principal de todo el sistema
            return View();
        }
    }
}
