using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.DTOs;

namespace PetsTudo.Services
{
    public interface ICartService
    {
        Task<List<CarrinhoItem>> GetCartAsync(string userId);
        Task AddToCartAsync(string userId, CarrinhoRequest request, IProductService productService);
        Task<bool> PurchaseCartAsync(string userId, IProductService productService);
        Task ClearCartAsync(string userId);
    }
}