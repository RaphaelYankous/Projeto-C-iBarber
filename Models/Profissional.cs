using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iBarber.Models
{
    [Table("Profissional")]
    public class Profissional
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        public string Telefone { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "O e-mail informado não é válido.")]
        public string Email { get; set; }

        [ForeignKey("Barbearia")]
        [Display(Name = "Barbearia")]
        public int BarbeariaId { get; set; }

        public Barbearia Barbearia { get; set; }

        [Display(Name = "Dias de Disponibilidade")]
        [Required(ErrorMessage = "Os dias de disponibilidade são obrigatórios.")]
        public DiaSemana DiasDisponibilidade { get; set; } = DiaSemana.Segunda | DiaSemana.Terca | DiaSemana.Quarta | DiaSemana.Quinta | DiaSemana.Sexta;

        [Display(Name = "Início do Expediente")]
        public TimeSpan? HorarioInicio { get; set; }

        [Display(Name = "Fim do Expediente")]
        public TimeSpan? HorarioFim { get; set; }
    }
} 