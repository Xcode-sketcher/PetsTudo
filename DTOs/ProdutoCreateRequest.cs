using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PetsTudo.DTOs
{
    public class ProdutoCreateRequest
    {
        public required string nome { get; set; } = null!;
        public required string descricao { get; set; } = null!;
        public required string fotoUrl { get; set; }
        public required decimal preco { get; set; }
        public string[]? tags { get; set; }
    }
}