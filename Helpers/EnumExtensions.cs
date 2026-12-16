using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace PetMatch.Helpers;

public static class EnumExtensions
{
    // Devolve o texto do [Display(Name = "...")] do valor do enum (ou o nome do próprio valor)
    public static string GetNomeExibicao(this Enum valor)
    {
        var membro = valor.GetType().GetMember(valor.ToString()).FirstOrDefault();
        var display = membro?.GetCustomAttribute<DisplayAttribute>();

        return display?.GetName() ?? valor.ToString();
    }
}
