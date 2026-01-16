using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.Models;

namespace PetsTudo.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Produto>> GetAllAsync();
        Task<Produto?> GetByIdAsync(int id);
        Task AddAsync(Produto produto);
        Task UpdateAsync(Produto produto);
        Task DeleteAsync(int id);
        Task<IEnumerable<Produto>> GetProductsByTagAsync(string tagName);
    }
}