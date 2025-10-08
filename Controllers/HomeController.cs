using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var message = new Message { Content = "ASP.NET Core MVC Uygulamasına Hoş Geldiniz!" };
            return View(message);
        }
    }
}
