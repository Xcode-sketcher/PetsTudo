using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.Models;
using PetsTudo.DTOs;

namespace PetsTudo.Services
{
    public interface IAuthService
    {
        public Task<string> GerarToken(string email);
        public Task<bool> ValidarUsuario(string email, string senha);
        public Task<UsuarioResponse> CadastrarUsuario(CadastroRequest cadastroRequest);
        public Task<string> LogarUsuario(LoginRequest loginRequest);
    }
}