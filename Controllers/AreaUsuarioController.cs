using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
using PetMatch.Models;

namespace PetMatch.Controllers;

// Área do usuário comum: ver os pets disponíveis e pedir para adotar.
// O admin não entra aqui (ele tem a tela de gerenciamento em /Pets).
[Authorize(Roles = "Usuario")]
public class AreaUsuarioController : Controller
{
    private readonly AppDbContext _context;

    public AreaUsuarioController(AppDbContext context)
    {
        _context = context;
    }

    // Id de quem está logado (guardado no cookie na hora do login)
    private int UsuarioId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    // GET: /AreaUsuario?busca=mel&especie=1  (lista só os pets disponíveis)
    public async Task<IActionResult> Index(string? busca, EspecieAnimal? especie)
    {
        var consulta = _context.Pets.AsNoTracking()
            .Where(p => p.Status == StatusAdocao.Disponivel);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();

            consulta = consulta.Where(p => p.Nome.Contains(termo)
                                        || (p.Raca != null && p.Raca.Contains(termo))
                                        || p.NomeOng.Contains(termo));
        }

        if (especie.HasValue)
        {
            consulta = consulta.Where(p => p.Especie == especie);
        }

        // pets que ESTA pessoa já pediu para adotar (aparecem num bloco separado, com o botão de cancelar)
        var meuId = UsuarioId;

        ViewData["MeusPedidos"] = await _context.Pets.AsNoTracking()
            .Where(p => p.AdotanteId == meuId && p.Status == StatusAdocao.EmProcessoDeAdocao)
            .OrderBy(p => p.Nome)
            .ToListAsync();

        ViewData["Busca"] = busca;
        ViewData["Especie"] = especie;

        var pets = await consulta.OrderBy(p => p.Nome).ToListAsync();

        return View(pets);
    }

    // GET: /AreaUsuario/Detalhes/5
    public async Task<IActionResult> Detalhes(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pet = await _context.Pets.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        if (pet == null)
        {
            return NotFound();
        }

        return View(pet);
    }

    // POST: /AreaUsuario/Solicitar/5  (botão "Quero adotar")
    // O status muda sozinho para "Em processo de adoção", sem o admin fazer nada.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Solicitar(int id)
    {
        var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == id);

        if (pet == null)
        {
            return NotFound();
        }

        // confere na hora do clique: se outra pessoa chegou primeiro, não deixa
        if (pet.Status != StatusAdocao.Disponivel)
        {
            TempData["Erro"] = $"{pet.Nome} não está mais disponível para adoção.";
            return RedirectToAction(nameof(Index));
        }

        pet.Status = StatusAdocao.EmProcessoDeAdocao;
        pet.AdotanteId = UsuarioId;
        pet.DataSolicitacao = DateTime.Now;

        await _context.SaveChangesAsync();

        TempData["Mensagem"] = $"Pedido de adoção de {pet.Nome} enviado!.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /AreaUsuario/Cancelar/5  (botão "Cancelar pedido")
    // O pet volta a ficar disponível para todo mundo.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id)
    {
        var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == id);

        if (pet == null)
        {
            return NotFound();
        }

        // só quem fez o pedido pode cancelar
        if (pet.Status != StatusAdocao.EmProcessoDeAdocao || pet.AdotanteId != UsuarioId)
        {
            TempData["Erro"] = "Você não pode cancelar esse pedido.";
            return RedirectToAction(nameof(Index));
        }

        pet.Status = StatusAdocao.Disponivel;
        pet.AdotanteId = null;
        pet.DataSolicitacao = null;

        await _context.SaveChangesAsync();

        TempData["Mensagem"] = $"Pedido cancelado. {pet.Nome} voltou a ficar disponível.";
        return RedirectToAction(nameof(Index));
    }
}