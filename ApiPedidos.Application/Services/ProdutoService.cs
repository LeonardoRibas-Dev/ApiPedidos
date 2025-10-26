using ApiPedidos.Domain.Entities;
using ApiPedidos.Domain.Interfaces;

namespace ApiPedidos.Application.Services
{
    public class ProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task<Produto> CriarProdutoAsync(string nome, decimal preco)
        {
            var produto = new Produto(nome, preco);
            await _produtoRepository.AddAsync(produto);
            return produto;
        }


        public async Task<IEnumerable<Produto>> ListarProdutosAsync()
        {
            return await _produtoRepository.GetAllAsync();
        }

        public async Task<Produto?> ObterProdutoPorIdAsync(int id)
        {
            return await _produtoRepository.GetByIdAsync(id);
        }
    }
}
