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
    public class PetsAdminController : ControllerBase
    {
        private IPetsService _petsService;
        public PetsAdminController(IPetsService petsService)
        {
            _petsService = petsService;
        }
        //POST - api/pets
        [HttpPost]
        public async Task<IActionResult> CriarPet([FromBody] PetsCreateRequest pets)
        {
            await _petsService.AddPetAsync(pets);
            return Created();
        }
        //PUT - api/pets/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> AtualizarPet(int id, [FromBody] PetsPutRequest pets)
        {
            if (id <= 0) return BadRequest();

            try
            {
                await _petsService.UpdatePetAsync(id, pets);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
        //DELETE - api/pets/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletarPet(int id)
        {
            if (id <= 0) return BadRequest();

            var pet = await _petsService.GetPetByIdAsync(id);
            if (pet == null) return NotFound();

            await _petsService.DeletePetAsync(id);
            return Ok();
        }
    }
}