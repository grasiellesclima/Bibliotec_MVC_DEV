using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace bibliotec_MVC_dev.Models
{
    public class Usuario
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(20)]
        public string Matricula { get; set; } = null!;


        public bool Ativo { get; set; }

        [Required]
        [StringLength(100)]

        public string Nome { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Senha { get; set; } = null!;

        [Required]
        [StringLength(11)]
        public string Numcel { get; set; } = null!;


        public bool TipoBib { get; set; } 
        // 0 ou false= aluno;, 1 ou true = bibliotecaria

        public ICollection<Reserva> reservas {get; set; } = new
        List<Reserva>();



    }
}