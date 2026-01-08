using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PetsTudo.Models
{
    public class Pets
    {
        public int Id { get; set; }
        public string nome { get; set; }
        public string raca { get; set; }
        public string tipo { get; set; }
        public int idade { get; set; }
        public int peso { get; set; }
        public string descricao { get; set; }
        public string fotoUrl { get; set; }
        public DateTime dataCriacao { get; set; }
        public DateTime? dataAtualizacao { get; set; }
    }
}