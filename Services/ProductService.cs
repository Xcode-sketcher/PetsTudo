using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PetsTudo.DTOs;
using PetsTudo.Models;
using PetsTudo.Repositories;

namespace PetsTudo.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ITagRepository _tagRepository;

        public ProductService(IProductRepository productRepository, ITagRepository tagRepository)
        {
            _productRepository = productRepository;
            _tagRepository = tagRepository;
        }

        public Task AddProductAsync(Produto produto) =>
            _productRepository.AddAsync(produto);

        public Task DeleteProductAsync(int id) =>
            _productRepository.DeleteAsync(id);

        public Task<IEnumerable<Produto>> GetAllProductsAsync() =>
            _productRepository.GetAllAsync();

        public Task<Produto?> GetProductByIdAsync(int id) =>
            _productRepository.GetByIdAsync(id);

        public Task<IEnumerable<Produto>> GetProductsByTagAsync(string tagName) =>
            _productRepository.GetProductsByTagAsync(tagName);

        public async Task<bool> UpdateProductAsync(int id, ProdutoPutRequest Produto)
        {
            var produtoExistente = await _productRepository.GetByIdAsync(id);
            if (produtoExistente == null)
            {
                return false;
            }
            if (Produto.nome != null) produtoExistente.nome = Produto.nome;
            if (Produto.descricao != null) produtoExistente.descricao = Produto.descricao;
            if (Produto.fotoUrl != null) produtoExistente.fotoUrl = Produto.fotoUrl;
            if (Produto.preco != null) produtoExistente.preco = (decimal)Produto.preco;
            if (Produto.tags != null)
            {
                produtoExistente.Tags.Clear();
                foreach (var tagNome in Produto.tags)
                {
                    var tag = await GetOrCreateTagByNameAsync(tagNome);
                    produtoExistente.Tags.Add(tag);
                }
            }

            await _productRepository.UpdateAsync(produtoExistente);
            return true;
        }


        public async Task<Tag> GetOrCreateTagByNameAsync(string nome)
        {
            var tag = await _tagRepository.GetByNameAsync(nome);
            if (tag != null) return tag;

            tag = new Tag { nome = nome };
            await _tagRepository.AddAsync(tag);
            return tag;
        }
        public async Task<bool> DecreaseProductStockAsync(int produtoId, int quantidade)
        {
            var produto = await _productRepository.GetByIdAsync(produtoId);
            if (produto == null || produto.estoque < quantidade)
            {
                return false;
            }

            produto.estoque -= quantidade;
            await _productRepository.UpdateAsync(produto);
            return true;
        }
    }
}