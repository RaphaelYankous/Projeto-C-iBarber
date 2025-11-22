using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iBarber.Models
{
    public class Profissional
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        public string Nome { get; set; }

        public string Telefone { get; set; }
        public string Email { get; set; }

        public int BarbeariaId { get; set; }
        public Barbearia Barbearia { get; set; }

        // --- NOVOS CAMPOS DE HORÁRIO ---

        [Display(Name = "Início do Expediente")]
        [DataType(DataType.Time)]
        public TimeSpan HorarioInicio { get; set; } = new TimeSpan(8, 0, 0); // Padrão 08:00

        [Display(Name = "Fim do Expediente")]
        [DataType(DataType.Time)]
        public TimeSpan HorarioFim { get; set; } = new TimeSpan(18, 0, 0); // Padrão 18:00

        // Armazena os dias como texto: "1,2,3,4,5,6" (0=Domingo, 6=Sábado)
        public string? DiasTrabalho { get; set; }

        // Propriedade auxiliar apenas para a Tela (não vai para o banco direto)
        [NotMapped]
        public List<int> DiasSelecionados { get; set; } = new List<int>();
    }
}