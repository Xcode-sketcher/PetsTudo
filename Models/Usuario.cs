using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PetsTudo.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public required string nome { get; set; }
        [EmailAddress]
        public required string email { get; set; }
        public required string senha { get; set; }
        public required string perfil { get; set; }
        public DateTime dataCriacao { get; set; }
        public DateTime? dataAtualizacao { get; set; }
    }
}