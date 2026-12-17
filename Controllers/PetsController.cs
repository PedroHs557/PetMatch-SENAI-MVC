using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetMatch.Data;
using PetMatch.Models;

namespace PetMatch.Controllers;

// Só o administrador entra aqui. Quem não está logado vai para o login,
// e usuário comum cai na página de "acesso negado".
[Authorize(Roles = "Admin")]
public class PetsController : Controller
{
    private readonly AppDbContext _context;

    public PetsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Pets?busca=mel&especie=1  (consultar / listar, com busca e filtro)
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

    // GET: /Pets/Details/5  (consultar um pet)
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

    // GET: /Pets/Create  (cadastrar)
    public IActionResult Create()
    {
        return View(new Pet());
    }

    // POST: /Pets/Create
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

    // GET: /Pets/Edit/5  (editar)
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

    // POST: /Pets/Edit/5
    // Carrega o pet do banco e atualiza só os campos permitidos (evita overposting e preserva DataCadastro)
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

    // GET: /Pets/Delete/5  (tela de confirmação)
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

    // POST: /Pets/Delete/5  (excluir)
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