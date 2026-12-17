using System.ComponentModel.DataAnnotations;

namespace PetMatch.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string SenhaHash { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Perfil { get; set; } = "Usuario";

    public DateTime DataCadastro { get; set; } = DateTime.Now;
}
