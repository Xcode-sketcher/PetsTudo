using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.DTOs;
using PetsTudo.Models;
using PetsTudo.Repositories;

namespace PetsTudo.Services
{
    public interface IPetsService
    {
        Task<IEnumerable<Pets>> GetPetsAsync();
        Task<Pets?> GetPetByIdAsync(int id);
        Task AddPetAsync(PetsCreateRequest pet);
        Task UpdatePetAsync(int id, PetsPutRequest request);
        Task DeletePetAsync(int id);

    }
}