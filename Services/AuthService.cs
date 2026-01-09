using System;
using System.Threading.Tasks;
using PetsTudo.DTOs;
using PetsTudo.Models;
using PetsTudo.Repositories;

namespace PetsTudo.Services
{
    public class AuthService : IAuthService
    {
        private readonly ITokenService _tokenService;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public AuthService(ITokenService tokenService, IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _tokenService = tokenService;
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }
        public async Task<string> GerarToken(string email)
        {
            var usuario = await _userRepository.GetByEmailAsync(email);
            if (usuario == null) throw new Exception("Usuário não encontrado.");
            return _tokenService.GerarToken(usuario);
        }

        public async Task<bool> ValidarUsuario(string email, string senha)
        {
            var usuario = await _userRepository.GetByEmailAsync(email);
            if (usuario == null) return false;
            return _passwordHasher.Verify(senha, usuario.senha);
        }

        public async Task<UsuarioResponse> CadastrarUsuario(CadastroRequest cadastroRequest)
        {
            var hashedSenha = _passwordHasher.Hash(cadastroRequest.senha);
            var novoUsuario = new Usuario
            {
                nome = cadastroRequest.nome,
                email = cadastroRequest.email,
                senha = hashedSenha,
                perfil = "Usuario",
                dataCriacao = DateTime.UtcNow
            };

            await _userRepository.AddAsync(novoUsuario);

            return new UsuarioResponse
            {
                Id = novoUsuario.Id,
                nome = novoUsuario.nome,
                email = novoUsuario.email,
                perfil = novoUsuario.perfil
            };
        }
        public async Task<UsuarioResponse> CadastrarUsuarioAdmin(CadastroRequest cadastroRequest)
        {
            var hashedSenha = _passwordHasher.Hash(cadastroRequest.senha);
            var novoUsuario = new Usuario
            {
                nome = cadastroRequest.nome,
                email = cadastroRequest.email,
                senha = hashedSenha,
                perfil = "Admin",
                dataCriacao = DateTime.UtcNow
            };

            await _userRepository.AddAsync(novoUsuario);

            return new UsuarioResponse
            {
                Id = novoUsuario.Id,
                nome = novoUsuario.nome,
                email = novoUsuario.email,
                perfil = novoUsuario.perfil
            };
        }
        public async Task<string> LogarUsuario(PetsTudo.DTOs.LoginRequest loginRequest)
        {
            var usuario = await _userRepository.GetByEmailAsync(loginRequest.email);
            if (usuario != null && _passwordHasher.Verify(loginRequest.senha, usuario.senha))
            {
                return _tokenService.GerarToken(usuario);
            }
            return null;
        }
    }
}