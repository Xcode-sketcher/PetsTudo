using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.Models;
using PetsTudo.Data;
using Microsoft.VisualBasic;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace PetsTudo.Repositories
{
    public class PetsRepository : IPetsRepository
    {
        private readonly AppDbContext _context;
        public PetsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddPetAsync(Pets pet)
        {
            _context.Pets.Add(pet);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePetAsync(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet != null)
                _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Pets>> GetAllPetsAsync()
        {
            return await _context.Pets.ToListAsync();
        }

        public async Task<Pets?> GetPetByIdAsync(int id)
        {
            return await _context.Pets.FindAsync(id);
        }

        public async Task UpdatePetAsync(Pets pet)
        {
            _context.Pets.Update(pet);
            await _context.SaveChangesAsync();
        }
    }
}