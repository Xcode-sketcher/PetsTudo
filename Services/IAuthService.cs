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
        Task<string> GerarToken(string email);
        Task<bool> ValidarUsuario(string email, string senha);
        Task<UsuarioResponse> CadastrarUsuario(CadastroRequest cadastroRequest);
        Task<UsuarioResponse> CadastrarUsuarioAdmin(CadastroRequest cadastroRequest);
        Task<string> LogarUsuario(LoginRequest loginRequest);
    }
}