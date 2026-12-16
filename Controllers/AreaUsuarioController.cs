using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PetMatch.Controllers;

// Página provisória: a interface do usuário vai ser feita na próxima etapa
[Authorize]
public class AreaUsuarioController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
