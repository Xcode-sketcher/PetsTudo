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
        private readonly ICartService _cartService;

        public ProdutoController(IProductService produtoService, ICartService cartService)
        {
            _produtoService = produtoService;
            _cartService = cartService;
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
        //POST - api/produto/carrinho
        [HttpPost("carrinho")]
        public async Task<IActionResult> AdicionarAoCarrinho([FromBody] CarrinhoRequest carrinhorequest)
        {
            var userId = User.Identity?.Name;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            try
            {
                await _cartService.AddToCartAsync(userId, carrinhorequest, _produtoService);
                var produto = await _produtoService.GetProductByIdAsync(carrinhorequest.ProdutoId);
                return Ok(new { Mensage = "Produto Adicionado ao Carrinho com Sucesso!", Produto = produto, Quantidade = carrinhorequest.Quantidade });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        //POST - api/produto/comprar
        [HttpPost("comprar")]
        public async Task<IActionResult> ComprarProduto()
        {
            var userId = User.Identity?.Name;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var carrinho = await _cartService.GetCartAsync(userId);
            if (!carrinho.Any())
            {
                return BadRequest("Carrinho vazio.");
            }

            var sucesso = await _cartService.PurchaseCartAsync(userId, _produtoService);
            if (!sucesso)
            {
                return BadRequest("Erro ao processar compra. Verifique estoque dos produtos.");
            }

            return Ok(new { Mensage = "Compra Realizada Com Sucesso!", ItensComprados = carrinho.Select(i => new { i.ProdutoId, i.Quantidade }) });
        }
    }
}