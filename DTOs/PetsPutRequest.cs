using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PetsTudo.DTOs
{
    public class PetsPutRequest
    {
        public string? nome { get; set; }
        public string? raca { get; set; }
        public string? tipo { get; set; }
        public int? idade { get; set; }
        public int? peso { get; set; }
        public string? descricao { get; set; }
        public string? fotoUrl { get; set; }
    }
}