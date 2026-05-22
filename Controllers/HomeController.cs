
using Microsoft.AspNetCore.Mvc;


namespace bibliotec_MVC_dev.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    
}
