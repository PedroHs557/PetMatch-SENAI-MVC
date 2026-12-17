using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
using PetMatch.Models;
using PetMatch.ViewModels;

namespace PetMatch.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _context;

    public AccountController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Account/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        // se a pessoa já está logada, não precisa ver o login de novo
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToLower();
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

        // BCrypt compara a senha digitada com o hash que está no banco.
        // A mesma mensagem serve para e-mail errado e senha errada.
        if (usuario == null || !BCrypt.Net.BCrypt.Verify(model.Senha, usuario.SenhaHash))
        {
            ModelState.AddModelError(string.Empty, "E-mail ou senha incorretos.");
            return View(model);
        }

        // "Claims" são os dados que ficam guardados no cookie de login.
        // O Role é o que o [Authorize(Roles = "Admin")] vai usar depois.
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Perfil)
        };

        var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        // "Lembrar de mim" marcado: o cookie fica por 7 dias, mesmo fechando o navegador
        var propriedades = new AuthenticationProperties { IsPersistent = model.Lembrar };

        if (model.Lembrar)
        {
            propriedades.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7);
        }

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidade),
            propriedades);

        // se a pessoa foi mandada para o login por tentar abrir outra página, volta para ela
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        // login normal (botão Entrar da Home): volta para a Home
        return RedirectToAction("Index", "Home");
    }

    // GET: /Account/Cadastro
    [HttpGet]
    public IActionResult Cadastro()
    {
        return View(new CadastroViewModel());
    }

    // POST: /Account/Cadastro
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastro(CadastroViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToLower();

        if (await _context.Usuarios.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError("Email", "Já existe uma conta com esse e-mail.");
            return View(model);
        }

        var usuario = new Usuario
        {
            Nome = model.Nome.Trim(),
            Email = email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(model.Senha), // vira o hash antes de ir para o banco
            Perfil = "Usuario", // quem se cadastra pelo site nunca é admin
            DataCadastro = DateTime.Now
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        TempData["Mensagem"] = "Conta criada com sucesso! Agora é só entrar.";
        return RedirectToAction(nameof(Login));
    }

    // GET: /Account/AcessoNegado (usuário logado tentando abrir uma página de admin)
    public IActionResult AcessoNegado()
    {
        return View();
    }

    // POST: /Account/Sair
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sair()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    // Admin vai para o gerenciamento de pets, usuário comum vai para a área dele
    private IActionResult RedirecionarPorPerfil(string perfil)
    {
        if (perfil == "Admin")
        {
            return RedirectToAction("Index", "Pets");
        }

        return RedirectToAction("Index", "AreaUsuario");
    }
}