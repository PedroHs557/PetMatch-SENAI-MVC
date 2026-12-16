using System.ComponentModel.DataAnnotations;

namespace PetMatch.Models;

public enum EspecieAnimal
{
    [Display(Name = "Cachorro")]
    Cachorro = 1,

    [Display(Name = "Gato")]
    Gato = 2,

    [Display(Name = "Outro")]
    Outro = 3
}

public enum SexoAnimal
{
    [Display(Name = "Macho")]
    Macho = 1,

    [Display(Name = "Fêmea")]
    Femea = 2
}

public enum PorteAnimal
{
    [Display(Name = "Pequeno")]
    Pequeno = 1,

    [Display(Name = "Médio")]
    Medio = 2,

    [Display(Name = "Grande")]
    Grande = 3
}

public enum StatusAdocao
{
    [Display(Name = "Disponível")]
    Disponivel = 1,

    [Display(Name = "Em processo de adoção")]
    EmProcessoDeAdocao = 2,

    [Display(Name = "Adotado")]
    Adotado = 3
}
