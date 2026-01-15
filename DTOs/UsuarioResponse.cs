using System;

namespace PetsTudo.DTOs
{
    public class UsuarioResponse
    {
        public int Id { get; set; }
        public required string nome { get; set; }
        public required string email { get; set; }
        public required string perfil { get; set; }
    }
}
