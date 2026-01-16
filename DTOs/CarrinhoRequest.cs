using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PetsTudo.DTOs
{
    public class CarrinhoRequest
    {
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }
}