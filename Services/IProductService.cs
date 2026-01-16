using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.DTOs;
using PetsTudo.Models;

namespace PetsTudo.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Produto>> GetAllProductsAsync();
        Task<Produto?> GetProductByIdAsync(int id);
        Task AddProductAsync(Produto produto);
        Task<bool> UpdateProductAsync(int id, ProdutoPutRequest produto);
        Task DeleteProductAsync(int id);
        Task<Tag> GetOrCreateTagByNameAsync(string nome);
        Task<bool> DecreaseProductStockAsync(int produtoId, int quantidade);
        Task<IEnumerable<Produto>> GetProductsByTagAsync(string tagName);
    }
}