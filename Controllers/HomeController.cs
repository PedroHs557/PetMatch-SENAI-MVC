using Microsoft.AspNetCore.Mvc;

namespace PetMatch.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Encontrar(string? busca)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToAction("Login", "Account",
                new { returnUrl = Url.Action("Encontrar", "Home", new { busca }) });
        }

        if (User.IsInRole("Admin"))
        {
            return RedirectToAction("Index", "Pets", new { busca });
        }

        return RedirectToAction("Index", "AreaUsuario", new { busca });
    }

    public IActionResult Error()
    {
        return View();
    }
}