using Microsoft.EntityFrameworkCore;
using PetMatch.Models;

namespace PetMatch.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Pet> Pets => Set<Pet>();

    // LOGIN: tabela de usuários (admin e usuário comum)
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // LOGIN: não deixa dois usuários com o mesmo e-mail
        modelBuilder.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();

        // Pets de exemplo, só para a lista não começar vazia. Pode apagar depois pelo próprio site.
        modelBuilder.Entity<Pet>().HasData(
            new Pet
            {
                Id = 1,
                Nome = "Mel",
                Especie = EspecieAnimal.Cachorro,
                Raca = "Golden Retriever",
                Sexo = SexoAnimal.Femea,
                Porte = PorteAnimal.Medio,
                IdadeEmMeses = 3,
                Descricao = "Filhote brincalhona e carinhosa, adora colo e passeios ao ar livre.",
                FotoUrl = "/img/pet-2.png",
                Castrado = false,
                Vacinado = true,
                NomeOng = "ONG Patas Amigas",
                Status = StatusAdocao.Disponivel,
                DataCadastro = new DateTime(2026, 12, 15)
            },
            new Pet
            {
                Id = 2,
                Nome = "Thor",
                Especie = EspecieAnimal.Cachorro,
                Raca = "Border Collie",
                Sexo = SexoAnimal.Macho,
                Porte = PorteAnimal.Medio,
                IdadeEmMeses = 24,
                Descricao = "Esperto e cheio de energia, ideal para quem gosta de brincar e passear todos os dias.",
                FotoUrl = "/img/pet-4.png",
                Castrado = true,
                Vacinado = true,
                NomeOng = "ONG Patas Amigas",
                Status = StatusAdocao.Disponivel,
                DataCadastro = new DateTime(2026, 12, 15)
            },
            new Pet
            {
                Id = 3,
                Nome = "Pipoca",
                Especie = EspecieAnimal.Cachorro,
                Raca = "Chihuahua",
                Sexo = SexoAnimal.Femea,
                Porte = PorteAnimal.Pequeno,
                IdadeEmMeses = 18,
                Descricao = "Pequena, dócil e muito apegada, se dá bem em apartamento.",
                FotoUrl = "/img/pet-3.png",
                Castrado = true,
                Vacinado = true,
                NomeOng = "Abrigo Lar Feliz",
                Status = StatusAdocao.EmProcessoDeAdocao,
                DataCadastro = new DateTime(2026, 12, 15)
            },
            new Pet
            {
                Id = 4,
                Nome = "Bidu",
                Especie = EspecieAnimal.Cachorro,
                Raca = "Beagle",
                Sexo = SexoAnimal.Macho,
                Porte = PorteAnimal.Medio,
                IdadeEmMeses = 8,
                Descricao = "Curioso e muito sociável, adora conhecer gente nova e brincar no quintal.",
                FotoUrl = "/img/pet-9.png",
                Castrado = false,
                Vacinado = true,
                NomeOng = "Abrigo Lar Feliz",
                Status = StatusAdocao.Disponivel,
                DataCadastro = new DateTime(2026, 12, 15)
            });
    }
}
