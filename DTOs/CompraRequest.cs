using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PetsTudo.DTOs
{
    public class CompraRequest
    {
        [Required]
        public int ProdutoId { get; set; }

        [Required, Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser pelo menos 1.")]
        public int Quantidade { get; set; }
    }
}