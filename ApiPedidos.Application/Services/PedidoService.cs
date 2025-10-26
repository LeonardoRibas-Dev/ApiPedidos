using ApiPedidos.Domain.Entities;
using ApiPedidos.Domain.Interfaces;

namespace ApiPedidos.Application.Services
{
    public class PedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IProdutoRepository _produtoRepository;

        public PedidoService(IPedidoRepository pedidoRepository, IProdutoRepository produtoRepository)
        {
            _pedidoRepository = pedidoRepository;
            _produtoRepository = produtoRepository;
        }

        public async Task<Pedido> IniciarPedidoAsync()
        {
            var pedido = new Pedido();
            await _pedidoRepository.AddAsync(pedido);
            return pedido;
        }

        public async Task AdicionarProdutoAsync(int pedidoId, int produtoId, int quantidade)
        {
            var pedido = await _pedidoRepository.GetByIdAsync(pedidoId)
                ?? throw new KeyNotFoundException("Pedido não encontrado");

            var produto = await _produtoRepository.GetByIdAsync(produtoId)
                ?? throw new KeyNotFoundException("Produto não encontrado");

            pedido.AdicionarProduto(produto, quantidade);
            await _pedidoRepository.UpdateAsync(pedido);
        }

        public async Task FecharPedidoAsync(int pedidoId)
        {
            var pedido = await _pedidoRepository.GetByIdAsync(pedidoId)
                ?? throw new KeyNotFoundException("Pedido não encontrado");

            pedido.Fechar();
            await _pedidoRepository.UpdateAsync(pedido);
        }

        public async Task<IEnumerable<Pedido>> ListarPedidosAsync() => await _pedidoRepository.GetAllAsync();

        public async Task<Pedido?> ObterPedidoPorIdAsync(int id) => await _pedidoRepository.GetByIdAsync(id);
    }
}
