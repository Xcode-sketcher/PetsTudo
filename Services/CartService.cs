using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.DTOs;
using PetsTudo.Services;

namespace PetsTudo.Services
{
    public class CartService : ICartService
    {
        private readonly ConcurrentDictionary<string, List<CarrinhoItem>> _carrinhos = new();

        public Task<List<CarrinhoItem>> GetCartAsync(string userId)
        {
            _carrinhos.TryGetValue(userId, out var carrinho);
            return Task.FromResult(carrinho ?? new List<CarrinhoItem>());
        }

        public async Task AddToCartAsync(string userId, CarrinhoRequest request, IProductService productService)
        {
            var produto = await productService.GetProductByIdAsync(request.ProdutoId);
            if (produto == null)
            {
                throw new KeyNotFoundException("Produto não encontrado.");
            }

            if (request.Quantidade <= 0)
            {
                throw new ArgumentException("Quantidade deve ser maior que zero.");
            }

            var carrinho = _carrinhos.GetOrAdd(userId, _ => new List<CarrinhoItem>());
            var itemExistente = carrinho.FirstOrDefault(i => i.ProdutoId == request.ProdutoId);
            if (itemExistente != null)
            {
                itemExistente.Quantidade += request.Quantidade;
            }
            else
            {
                carrinho.Add(new CarrinhoItem
                {
                    ProdutoId = request.ProdutoId,
                    Quantidade = request.Quantidade,
                    Produto = produto
                });
            }
        }

        public async Task<bool> PurchaseCartAsync(string userId, IProductService productService)
        {
            if (!_carrinhos.TryGetValue(userId, out var carrinho) || !carrinho.Any())
            {
                return false;
            }

            foreach (var item in carrinho)
            {
                var sucesso = await productService.DecreaseProductStockAsync(item.ProdutoId, item.Quantidade);
                if (!sucesso)
                {
                    return false;
                }
            }


            _carrinhos.TryRemove(userId, out _);
            return true;
        }

        public Task ClearCartAsync(string userId)
        {
            _carrinhos.TryRemove(userId, out _);
            return Task.CompletedTask;
        }
    }
}