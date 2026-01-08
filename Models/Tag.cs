using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PetsTudo.Models
{
    public class Tag
    {
        public int Id { get; set; }
        public string nome { get; set; }
        public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    }
}