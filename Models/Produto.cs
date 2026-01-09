using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetsTudo.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string nome { get; set; }
        public string descricao { get; set; }
        public string fotoUrl { get; set; }
        public int estoque { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal preco { get; set; }
        public DateTime dataCriacao { get; set; }
        public DateTime? dataAtualizacao { get; set; }
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    }
}