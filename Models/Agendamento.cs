using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iBarber.Models
{
    [Table("Agendamento")]
    public class Agendamento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "A data e hora são obrigatórias.")]
        [Display(Name = "Horário")]
        public DateTime DataHora { get; set; }

        [ForeignKey("Usuario")]
        [Display(Name = "Cliente")]
        public int UsuarioId { get; set; } 

        [ForeignKey("Profissional")]
        [Display(Name = "Profissional")]
        public int ProfissionalId { get; set; }

        [ForeignKey("Servico")]
        [Display(Name = "Serviço")]
        public int ServicoId { get; set; }

        public virtual Usuario Usuario { get; set; }
        public virtual Profissional Profissional { get; set; }
        public virtual Servico Servico { get; set; }
        public StatusAgendamento Status { get; set; } = StatusAgendamento.Pendente;
        public virtual Avaliacao? Avaliacao { get; set; }
    }
    public enum StatusAgendamento
    {
        Pendente = 0,
        Confirmado = 1,
        Concluido = 2,
        Cancelado = 9
    }
}