using ApiPedidos.Domain.Entities;

namespace ApiPedidos.Domain.Interfaces
{
    public interface IPedidoRepository
    {
        Task AddAsync(Pedido pedido);
        Task<Pedido?> GetByIdAsync(int id);
        Task<IEnumerable<Pedido>> GetAllAsync();
        Task UpdateAsync(Pedido pedido);
    }
}
