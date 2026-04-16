using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace TodoApi.Controllers;

public class HelloWorldController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Welcome(string name, int numTimes = 1)
    {
        ViewData["Message"] = HtmlEncoder.Default.Encode("Hello " + name);
        ViewData["NumTimes"] = numTimes;

        return View();
    }
}
