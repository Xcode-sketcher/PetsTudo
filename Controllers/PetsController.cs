using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsTudo.Models;
using PetsTudo.Services;

namespace PetsTudo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PetsController : ControllerBase
    {
        private readonly IPetsService _petsService;
        public PetsController(IPetsService petsService)
        {
            _petsService = petsService;
        }
        //GET - api/pets
        [HttpGet]
        public async Task<IActionResult> ListarPets()
        {
            var pets = await _petsService.GetPetsAsync();
            return Ok(pets);
        }
        //GET - api/pets/{id}
        [HttpGet("id:int")]
        public async Task<IActionResult> ListarPetPorId(int id)
        {
            if (id <= 0) return BadRequest();
            var pet = await _petsService.GetPetByIdAsync(id);
            if (pet == null) return NotFound();
            return Ok(pet);
        }
    }
}