using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.Services;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using PetsTudo.Data;
using PetsTudo.Models;
using Microsoft.AspNetCore.Identity.Data;
using PetsTudo.DTOs;

namespace PetsTudo.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        public AuthService(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }
        public async Task<string> GerarToken(string email)
        {
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:key"]);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Email, email)
                }),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpiresInMinutes"])),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return await Task.FromResult(tokenHandler.WriteToken(token));
        }

        public async Task<bool> ValidarUsuario(string email, string senha)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.email == email && u.senha == senha);
            return await Task.FromResult(usuario != null);
        }

        public async Task<Usuario> CadastrarUsuario(CadastroRequest cadastroRequest)
        {
            cadastroRequest.senha = BCrypt.Net.BCrypt.HashPassword(cadastroRequest.senha);
            var novoUsuario = new Usuario
            {
                nome = cadastroRequest.nome,
                email = cadastroRequest.email,
                senha = cadastroRequest.senha,
                perfil = "Usuario",
                dataCriacao = DateTime.UtcNow
            };

            _context.Usuarios.Add(novoUsuario);
            await _context.SaveChangesAsync();

            return await Task.FromResult(novoUsuario);
        }
        public async Task<string> LogarUsuario(PetsTudo.DTOs.LoginRequest loginRequest)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.email == loginRequest.email);
            if (usuario != null && BCrypt.Net.BCrypt.Verify(loginRequest.senha, usuario.senha))
            {
                var token = await GerarToken(usuario.email);
                return await Task.FromResult(token);
            }
            return await Task.FromResult<string?>(null);
        }
    }
}