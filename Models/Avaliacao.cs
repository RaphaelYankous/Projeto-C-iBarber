using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iBarber.Models
{
    [Table("Avaliacoes")]
    public class Avaliacao
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "A nota é obrigatória.")]
        [Range(1, 5, ErrorMessage = "A nota deve ser entre 1 e 5 estrelas.")]
        [Display(Name = "Nota (1 a 5)")]
        public int Nota { get; set; }

        [Display(Name = "Comentário")]
        [StringLength(500, ErrorMessage = "O comentário não pode exceder 500 caracteres.")]
        public string? Comentario { get; set; }

        [Display(Name = "Data da Avaliação")]
        public DateTime DataAvaliacao { get; set; } = DateTime.Now;

        // Aqui ligamos a Avaliação ao Agendamento
        [ForeignKey("Agendamento")]
        public int AgendamentoId { get; set; }
        public virtual Agendamento Agendamento { get; set; }
    }
}