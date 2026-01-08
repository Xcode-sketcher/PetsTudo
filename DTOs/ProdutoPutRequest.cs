using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace PetsTudo.DTOs
{
    public class ProdutoPutRequest
    {
        public string? nome { get; set; }
        public string? descricao { get; set; }
        public string? fotoUrl { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? preco { get; set; }
        public string[]? tags { get; set; }
    }
}