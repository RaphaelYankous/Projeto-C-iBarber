using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace iBarber.Models
{
    [Flags]
    public enum DiaSemana
    {
        [Display(Name = "Nenhum")]
        Nenhum = 0,
        [Display(Name = "Domingo")]
        Domingo = 1,
        [Display(Name = "Segunda-feira")]
        Segunda = 2,
        [Display(Name = "Terça-feira")]
        Terca = 4,
        [Display(Name = "Quarta-feira")]
        Quarta = 8,
        [Display(Name = "Quinta-feira")]
        Quinta = 16,
        [Display(Name = "Sexta-feira")]
        Sexta = 32,
        [Display(Name = "Sábado")]
        Sabado = 64,
        [Display(Name = "Todos os Dias")]
        Todos = Domingo | Segunda | Terca | Quarta | Quinta | Sexta | Sabado
    }

    public static class DiaSemanaExtensions
    {
        public static string GetDisplayNames(this DiaSemana dias)
        {
            if (dias == DiaSemana.Nenhum) return "Fechado";
            if (dias == DiaSemana.Todos) return "Todos os Dias";

            var daysList = Enum.GetValues(typeof(DiaSemana))
                .Cast<DiaSemana>()
                .Where(d => d != DiaSemana.Nenhum && d != DiaSemana.Todos && dias.HasFlag(d))
                .Select(d =>
                {
                    var memberInfo = d.GetType().GetMember(d.ToString()).FirstOrDefault();
                    var displayAttribute = memberInfo?.GetCustomAttributes(typeof(DisplayAttribute), false).FirstOrDefault() as DisplayAttribute;
                    return displayAttribute?.Name ?? d.ToString();
                })
                .ToList();

            return daysList.Any() ? string.Join(", ", daysList) : "Indefinido";
        }

        public static string GetDisplayName(this DiaSemana dia)
        {
            var memberInfo = dia.GetType().GetMember(dia.ToString()).FirstOrDefault();
            var displayAttribute = memberInfo?.GetCustomAttributes(typeof(DisplayAttribute), false).FirstOrDefault() as DisplayAttribute;
            return displayAttribute?.Name ?? dia.ToString();
        }
    }
}