using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iBarber.Models
{
    [Table("BloqueioAgenda")]
    public class BloqueioAgenda
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProfissionalId { get; set; }
        public Profissional Profissional { get; set; }

        [Required]
        [Display(Name = "Início do Bloqueio")]
        public DateTime DataHoraInicio { get; set; }

        [Required]
        [Display(Name = "Fim do Bloqueio")]
        public DateTime DataHoraFim { get; set; }

        [Display(Name = "Motivo (Opcional)")]
        public string? Motivo { get; set; } 
    }
}