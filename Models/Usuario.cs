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
        public string nome { get; set; }
        [EmailAddress]
        public string email { get; set; }
        public string senha { get; set; }
        public string perfil { get; set; }
        public DateTime dataCriacao { get; set; }
        public DateTime? dataAtualizacao { get; set; }
    }
}