using Microsoft.AspNetCore.Mvc;

namespace PetMatch.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    // Usado pela busca do header, pelo botão "Encontre seu pet" e pelo link do rodapé.
    // Quem não está logado vai para o login; quem está logado vai para a tela do seu perfil.
    public IActionResult Encontrar(string? busca)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToAction("Login", "Account");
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