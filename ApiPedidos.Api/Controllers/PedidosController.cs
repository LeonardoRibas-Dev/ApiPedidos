using ApiPedidos.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiPedidos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly PedidoService _service;

        public PedidosController(PedidoService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Criar()
        {
            var pedido = await _service.IniciarPedidoAsync();
            return CreatedAtAction(nameof(Obter), new { id = pedido.Id }, pedido);
        }

        [HttpPost("{pedidoId}/adicionar/{produtoId}")]
        public async Task<IActionResult> Adicionar(int pedidoId, int produtoId, [FromQuery] int quantidade = 1)
        {
            await _service.AdicionarProdutoAsync(pedidoId, produtoId, quantidade);
            return NoContent();
        }

        [HttpPost("{pedidoId}/fechar")]
        public async Task<IActionResult> Fechar(int pedidoId)
        {
            await _service.FecharPedidoAsync(pedidoId);
            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> Listar(
            [FromQuery] bool? fechado = null,
            [FromQuery] int? page = null,
            [FromQuery] int? pageSize = null)
        {
            var pedidos = await _service.ListarPedidosAsync();

            if (fechado.HasValue)
                pedidos = pedidos.Where(p => p.IsFechado == fechado.Value);

            // Se page e pageSize foram informados, aplicar paginação
            if (page.HasValue && pageSize.HasValue && page > 0 && pageSize > 0)
            {
                var total = pedidos.Count();
                var totalPages = (int)Math.Ceiling(total / (double)pageSize.Value);

                var result = pedidos
                    .Skip((page.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                return Ok(new
                {
                    page,
                    pageSize,
                    total,
                    totalPages,
                    data = result
                });
            }

            // Caso contrário, retorna todos os pedidos
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obter(int id)
        {
            var pedido = await _service.ObterPedidoPorIdAsync(id);
            return pedido != null ? Ok(pedido) : NotFound();
        }
    }
}
