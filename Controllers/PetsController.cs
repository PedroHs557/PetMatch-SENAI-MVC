using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
using PetMatch.Models;

namespace PetMatch.Controllers;

[Authorize(Roles = "Admin")]
public class PetsController : Controller
{
    private readonly AppDbContext _context;

    public PetsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? busca, EspecieAnimal? especie)
    {
        IQueryable<Pet> consulta = _context.Pets.AsNoTracking().Include(p => p.Adotante);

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

        ViewData["Busca"] = busca;
        ViewData["Especie"] = especie;

        var pets = await consulta.OrderBy(p => p.Nome).ToListAsync();

        return View(pets);
    }

    public async Task<IActionResult> Details(int? id)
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

    public IActionResult Create()
    {
        return View(new Pet());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nome,Especie,Raca,Sexo,Porte,IdadeEmMeses,Descricao,FotoUrl,Castrado,Vacinado,NomeOng,Status")] Pet pet)
    {
        if (!ModelState.IsValid)
        {
            return View(pet);
        }

        pet.DataCadastro = DateTime.Now;

        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();

        TempData["Mensagem"] = $"{pet.Nome} foi cadastrado(a) com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pet = await _context.Pets.FindAsync(id);

        if (pet == null)
        {
            return NotFound();
        }

        return View(pet);
    }

    [HttpPost, ActionName("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPost(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == id);

        if (pet == null)
        {
            return NotFound();
        }

        var atualizado = await TryUpdateModelAsync(pet, "",
            p => p.Nome, p => p.Especie, p => p.Raca, p => p.Sexo, p => p.Porte,
            p => p.IdadeEmMeses, p => p.Descricao, p => p.FotoUrl,
            p => p.Castrado, p => p.Vacinado, p => p.NomeOng, p => p.Status);

        if (atualizado)
        {
            try
            {
                await _context.SaveChangesAsync();

                TempData["Mensagem"] = $"Os dados de {pet.Nome} foram atualizados!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Não foi possível salvar as alterações. Tente novamente.");
            }
        }

        return View(pet);
    }

    public async Task<IActionResult> Delete(int? id)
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

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pet = await _context.Pets.FindAsync(id);

        if (pet != null)
        {
            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = $"{pet.Nome} foi excluído(a) com sucesso.";
        }

        return RedirectToAction(nameof(Index));
    }
}