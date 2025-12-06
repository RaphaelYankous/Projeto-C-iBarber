using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iBarber.Models
{
    [Table("Barbearia")]
    public class Barbearia
    {
        [Key]
        public int Id { get; set; }

        public int? AdminId { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        public string Telefone { get; set; }
        [Display(Name = "Endereço")]

        [Required(ErrorMessage = "O endereço é obrigatório.")]
        public string Endereco { get; set; }

        [Required(ErrorMessage = "O bairro é obrigatório.")]
        public string Bairro { get; set; }

        [Required(ErrorMessage = "A cidade é obrigatória.")]
        public string Cidade { get; set; }

        [Display(Name = "Logo da Barbearia")]
        public byte[]? Foto { get; set; }

        [Required]
        public TimeSpan Abertura { get; set; } = new TimeSpan(8, 0, 0); 

        [Required]
        public TimeSpan Fechamento { get; set; } = new TimeSpan(18, 0, 0); 

        [Display(Name = "Dias de Funcionamento")]
        [Required(ErrorMessage = "Os dias de funcionamento são obrigatórios.")]
        public DiaSemana DiasFuncionamento { get; set; } = DiaSemana.Segunda | DiaSemana.Terca | DiaSemana.Quarta | DiaSemana.Quinta | DiaSemana.Sexta | DiaSemana.Sabado;

        [Display(Name = "Latitude")]
        public double? Latitude { get; set; }

        [Display(Name = "Longitude")]
        public double? Longitude { get; set; }

        [NotMapped] 
        public double? DistanciaKm { get; set; }
    }
}