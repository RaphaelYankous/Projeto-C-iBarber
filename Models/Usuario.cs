using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iBarber.Models
{
    [Table("Usuarios")]
    public class Usuario : IValidatableObject
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Obrigatório inserir um Login de acesso")]
        [Display(Name = "Login (Usuário)")]
        public string Login { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório para recuperação de senha.")]
        [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; }
        public string? TokenRecuperacao { get; set; }
        public DateTime? DataExpiracaoToken { get; set; }

        [Required(ErrorMessage = "Obrigatório inserir um Nome ou Razão Social")]
        [Display(Name = "Nome / Razão Social")]
        public string Nome { get; set; }

        [DataType(DataType.Password)]
        public string Senha { get; set; }

        [Display(Name = "Documento (CPF ou CNPJ)")]
        [StringLength(20)]
        public string? CPF { get; set; } 

        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }
 
        [StringLength(9)]
        public string? CEP { get; set; }
        public string? Endereco { get; set; }
        public string? Numero { get; set; }

        [Display(Name = "Complemento (Apto/Bloco)")]
        public string? Complemento { get; set; } 
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? UF { get; set; }

        [Required]
        public Perfil Perfil { get; set; }

        public int? BarbeariaId { get; set; }
        public Barbearia Barbearia { get; set; }

        public int? ProfissionalId { get; set; }
        public Profissional Profissional { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Perfil == Perfil.Cliente)
            {
                if (string.IsNullOrEmpty(CPF))
                    yield return new ValidationResult("O CPF é obrigatório para clientes.", new[] { nameof(CPF) });
            }

            if (!string.IsNullOrEmpty(Login) && Login.Contains(" "))
            {
                yield return new ValidationResult("O Login não pode conter espaços.", new[] { nameof(Login) });
            }
        }
    }

    public enum Perfil
    {
        Master = 0,
        Admin = 1,
        Cliente = 2,
        Barbeiro = 3 
    }
}