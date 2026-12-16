using System.ComponentModel.DataAnnotations;

namespace PetMatch.ViewModels;

// Só os campos da tela de login (não vai para o banco)
public class LoginViewModel
{
    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "Digite um e-mail válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe sua senha.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;

    public bool Lembrar { get; set; }
}
