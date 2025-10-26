using ApiPedidos.Application.Services;
using ApiPedidos.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ApiPedidos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly ProdutoService _service;

        public ProdutosController(ProdutoService service)
        {
            _service = service;
        }

        /// <summary>
        /// Cadastra um novo produto.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarProdutoDto dto)
        {
            try
            {
                var produto = await _service.CriarProdutoAsync(dto.Nome, dto.Preco);
                return CreatedAtAction(nameof(ObterPorId), new { id = produto.Id }, produto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Lista todos os produtos cadastrados.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var produtos = await _service.ListarProdutosAsync();
            return Ok(produtos);
        }

        /// <summary>
        /// Obtém um produto específico pelo ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var produto = await _service.ObterProdutoPorIdAsync(id);
            return produto != null
                ? Ok(produto)
                : NotFound(new { message = "Produto não encontrado." });
        }
    }

    /// <summary>
    /// DTO para criação de produto.
    /// </summary>
    public record CriarProdutoDto(string Nome, decimal Preco);
}
