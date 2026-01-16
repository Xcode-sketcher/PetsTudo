using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsTudo.DTOs;
using PetsTudo.Services;

namespace PetsTudo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProdutoController : ControllerBase
    {
        private readonly IProductService _produtoService;
        public ProdutoController(IProductService produtoService)
        {
            _produtoService = produtoService;
        }

        //GET - api/produto
        [HttpGet]
        public async Task<IActionResult> ListarTodosProdutos()
        {
            var produtos = await _produtoService.GetAllProductsAsync();
            return Ok(produtos);
        }

        //GET - api/produto/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterProdutoPorId(int id)
        {
            var produto = await _produtoService.GetProductByIdAsync(id);
            if (produto == null)
            {
                return NotFound();
            }
            return Ok(produto);
        }

        //GET - api/produto/tag/{tagName}
        [HttpGet("tag/{tagName}")]
        public async Task<IActionResult> ListarProdutosPorTag(string tagName)
        {
            if (string.IsNullOrWhiteSpace(tagName))
            {
                return BadRequest("O nome da tag não pode ser vazio.");
            }

            var produtos = await _produtoService.GetProductsByTagAsync(tagName);
            return Ok(produtos);
        }
        //POST - api/produto/comprar
        [HttpPost("comprar")]
        public async Task<IActionResult> ComprarProduto([FromBody] CompraRequest comprarequest)
        {
            var sucesso = await _produtoService.DecreaseProductStockAsync(comprarequest.ProdutoId, comprarequest.Quantidade);
            if (!sucesso)
            {
                return BadRequest("Produto não encontrado ou estoque insuficiente.");
            }

            return Ok(new { Mensage = "Compra Realizada Com Sucesso!", ProdutoId = comprarequest.ProdutoId, Quantidade = comprarequest.Quantidade });
        }
    }
}