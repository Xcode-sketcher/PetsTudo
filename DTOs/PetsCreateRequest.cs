using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace PetsTudo.DTOs
{
    public class PetsCreateRequest
    {
        public required string nome { get; set; }
        public required string raca { get; set; }
        public required string tipo { get; set; }
        public required int idade { get; set; }
        public required int peso { get; set; }
        public required string descricao { get; set; }
        public required string fotoUrl { get; set; }
    }
}