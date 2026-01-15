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
        [HttpGet]
        public async Task<IActionResult> CriarPet([FromBody] PetsCreateRequest pets)
        {
            var pet = _petsService.AddPetAsync(pets);

            return Created();
        }
    }
}