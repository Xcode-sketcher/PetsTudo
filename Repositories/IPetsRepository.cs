using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.Models;

namespace PetsTudo.Repositories
{
    public interface IPetsRepository
    {
        Task<IEnumerable<Pets>> GetAllPetsAsync();
        Task<Pets?> GetPetByIdAsync(int id);
        Task AddPetAsync(Pets pet);
        Task UpdatePetAsync(Pets pet);
        Task DeletePetAsync(int id);
    }
}