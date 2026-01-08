using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

        public Task UpdateProductAsync(Produto produto) =>
            _productRepository.UpdateAsync(produto);

        public async Task<Tag> GetOrCreateTagByNameAsync(string nome)
        {
            var tag = await _tagRepository.GetByNameAsync(nome);
            if (tag != null) return tag;

            tag = new Tag { nome = nome };
            await _tagRepository.AddAsync(tag);
            return tag;
        }
    }
}