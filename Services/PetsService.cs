using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.Models;

namespace PetsTudo.Services
{
    public class PetsService : IPetsService
    {
        private readonly IPetsService _petsService;
        public PetsService(IPetsService petsService)
        {
            _petsService = petsService;
        }
        public Task AddPetAsync(Pets pet) =>
            _petsService.AddPetAsync(pet);

        public Task DeletePetAsync(int id) =>
            _petsService.DeletePetAsync(id);

        public Task<Pets> GetPetByIdAsync(int id) =>
            _petsService.GetPetByIdAsync(id);

        public Task<IEnumerable<Pets>> GetPetsAsync() =>
            _petsService.GetPetsAsync();

        public Task UpdatePetAsync(Pets pet) =>
            _petsService.UpdatePetAsync(pet);
    }
}