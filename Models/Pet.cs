using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetMatch.Models;

public class Pet
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do pet.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 50 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    // Os campos de seleção são anuláveis para o [Required] funcionar com a opção "Selecione..."
    [Required(ErrorMessage = "Selecione a espécie.")]
    [Display(Name = "Espécie")]
    public EspecieAnimal? Especie { get; set; }

    [StringLength(50, ErrorMessage = "A raça deve ter no máximo 50 caracteres.")]
    [Display(Name = "Raça")]
    public string? Raca { get; set; }

    [Required(ErrorMessage = "Selecione o sexo.")]
    [Display(Name = "Sexo")]
    public SexoAnimal? Sexo { get; set; }

    [Required(ErrorMessage = "Selecione o porte.")]
    [Display(Name = "Porte")]
    public PorteAnimal? Porte { get; set; }

    [Required(ErrorMessage = "Informe a idade do pet.")]
    [Range(0, 360, ErrorMessage = "A idade deve estar entre 0 e 360 meses.")]
    [Display(Name = "Idade (em meses)")]
    public int? IdadeEmMeses { get; set; }

    [Required(ErrorMessage = "Conte um pouco sobre o pet.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "A descrição deve ter entre 10 e 500 caracteres.")]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "O link da foto deve ter no máximo 300 caracteres.")]
    [RegularExpression(@"^(https?://|/).+", ErrorMessage = "Informe um link que comece com http://, https:// ou /.")]
    [Display(Name = "Foto (link)")]
    public string? FotoUrl { get; set; }

    [Display(Name = "Castrado(a)")]
    public bool Castrado { get; set; }

    [Display(Name = "Vacinado(a)")]
    public bool Vacinado { get; set; }

    [Required(ErrorMessage = "Informe a ONG ou abrigo responsável.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome da ONG ou abrigo deve ter entre 3 e 100 caracteres.")]
    [Display(Name = "ONG ou abrigo responsável")]
    public string NomeOng { get; set; } = string.Empty;

    [Display(Name = "Situação")]
    public StatusAdocao Status { get; set; } = StatusAdocao.Disponivel;

    [Display(Name = "Cadastrado em")]
    [DataType(DataType.Date)]
    public DateTime DataCadastro { get; set; } = DateTime.Now;

    // ADOÇÃO: quem pediu para adotar e quando.
    // Esses campos são preenchidos sozinhos quando o usuário clica em "Quero adotar".
    public int? AdotanteId { get; set; }

    public Usuario? Adotante { get; set; }

    [Display(Name = "Pedido feito em")]
    public DateTime? DataSolicitacao { get; set; }

    // Só para exibição, não vai para o banco
    [NotMapped]
    public string IdadeFormatada
    {
        get
        {
            var meses = IdadeEmMeses ?? 0;
            var anos = meses / 12;
            var resto = meses % 12;

            if (anos == 0)
            {
                return $"{meses} {(meses == 1 ? "mês" : "meses")}";
            }

            var textoAnos = $"{anos} {(anos == 1 ? "ano" : "anos")}";

            return resto == 0
                ? textoAnos
                : $"{textoAnos} e {resto} {(resto == 1 ? "mês" : "meses")}";
        }
    }
}