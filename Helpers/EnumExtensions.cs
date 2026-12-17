using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace PetMatch.Helpers;

public static class EnumExtensions
{
    public static string GetNomeExibicao(this Enum valor)
    {
        var membro = valor.GetType().GetMember(valor.ToString()).FirstOrDefault();
        var display = membro?.GetCustomAttribute<DisplayAttribute>();

        return display?.GetName() ?? valor.ToString();
    }
}
