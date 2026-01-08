using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
        public AuthController(IConfiguration configuration, IAuthService authService)
        {
            _configuration = configuration;
            _authService = authService;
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
    }
}