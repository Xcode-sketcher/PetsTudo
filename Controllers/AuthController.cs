using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsTudo.DTOs;
using PetsTudo.Services;

namespace PetsTudo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IAuthService _authService;
        private readonly ITokenBlacklistService _tokenBlacklistService;

        public AuthController(IConfiguration configuration, IAuthService authService, ITokenBlacklistService tokenBlacklistService)
        {
            _configuration = configuration;
            _authService = authService;
            _tokenBlacklistService = tokenBlacklistService;
        }

        //POST - api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            var token = await _authService.LogarUsuario(loginRequest);
            if (token == null)
            {
                return Unauthorized();
            }
            return Ok(new { Token = token });
        }
        //POST - api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Cadastrar([FromBody] CadastroRequest cadastroRequest)
        {
            var usuario = await _authService.CadastrarUsuario(cadastroRequest);
            return await Task.FromResult(CreatedAtAction(nameof(Cadastrar), new { id = usuario.Id }, usuario));
        }
        [HttpPost("register/admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CadastrarAdmin([FromBody] CadastroRequest cadastroRequest)
        {
            var usuario = await _authService.CadastrarUsuarioAdmin(cadastroRequest);
            return await Task.FromResult(CreatedAtAction(nameof(CadastrarAdmin), new { id = usuario.Id }, usuario));
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Token inválido ou inexistente.");
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();

            if (!string.IsNullOrEmpty(token))
            {
                _tokenBlacklistService.AddToBlacklist(token);
            }
            return Ok(new { Message = "Logout realizado com sucesso." });
        }
    }
}