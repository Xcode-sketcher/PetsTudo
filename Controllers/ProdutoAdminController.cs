using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsTudo.Services;
using PetsTudo.Models;
using PetsTudo.DTOs;

namespace PetsTudo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ProdutoAdminController : ControllerBase
    {
        private readonly IProductService _produtoService;
        public ProdutoAdminController(IProductService produtoService)
        {
            _produtoService = produtoService;
        }

        //POST - api/produtoadmin
        [HttpPost]
        public async Task<IActionResult> AdicionarProduto([FromBody] ProdutoCreateRequest dto)
        {
            var produto = new Produto
            {
                nome = dto.nome,
                descricao = dto.descricao,
                fotoUrl = dto.fotoUrl ?? "",
                preco = dto.preco,
                dataCriacao = DateTime.UtcNow
            };

            if (dto.tags != null)
            {
                foreach (var tagNome in dto.tags)
                {
                    var tag = await _produtoService.GetOrCreateTagByNameAsync(tagNome);
                    produto.Tags.Add(tag);
                }
            }

            await _produtoService.AddProductAsync(produto);

            return Created($"api/produto/{produto.Id}", produto);
        }
        //PUT - api/produtoadmin/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarProduto(int id, [FromBody] ProdutoPutRequest produto)
        {
            if (!await _produtoService.UpdateProductAsync(id, produto))
            {
                return BadRequest();
            }

            return NoContent();
        }
        //DELETE - api/produtoadmin/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarProduto(int id)
        {
            var produtoExistente = await _produtoService.GetProductByIdAsync(id);
            if (produtoExistente == null)
            {
                return NotFound();
            }

            await _produtoService.DeleteProductAsync(id);
            return NoContent();
        }
    }
}