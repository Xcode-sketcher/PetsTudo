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
        [HttpPost]
        public async Task<IActionResult> CriarPet([FromBody] PetsCreateRequest pets)
        {
            var pet = _petsService.AddPetAsync(pets);

            return Created();
        }
        [HttpPut]
        public async Task<IActionResult> AtualizarPet(int id, [FromBody] PetsPutRequest pets)
        {
            await _petsService.UpdatePetAsync(id, pets);
            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult> DeletarPet(int id)
        {
            await _petsService.DeletePetAsync(id);
            return Ok();
        }
    }
}