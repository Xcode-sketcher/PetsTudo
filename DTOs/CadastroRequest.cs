using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PetsTudo.DTOs
{
    public class CadastroRequest
    {
        public required string nome { get; set; }
        public required string email { get; set; }
        public required string senha { get; set; }
    }
}