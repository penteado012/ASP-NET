using Microsoft.AspNetCore.Mvc;
using SistemaEstoque.Web.Models;
using System.Diagnostics;

//Matheus Penteado - CB3031501
//Davi Leite Coelho - CB303142x

namespace SistemaEstoque.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
