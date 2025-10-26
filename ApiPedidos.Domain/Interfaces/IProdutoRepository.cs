using ApiPedidos.Domain.Entities;

namespace ApiPedidos.Domain.Interfaces
{
    public interface IProdutoRepository
    {
        Task<Produto?> GetByIdAsync(int id);
        Task<IEnumerable<Produto>> GetAllAsync();
        Task AddAsync(Produto produto);
    }
}
