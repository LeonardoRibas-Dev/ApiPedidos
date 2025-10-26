namespace ApiPedidos.Domain.Entities
{
    public class ItemPedido
    {
        public int Id { get; private set; }
        public int PedidoId { get; private set; }
        public int ProdutoId { get; private set; }

        public Produto Produto { get; private set; } = null!;
        public int Quantidade { get; private set; }

        protected ItemPedido() { }

        public ItemPedido(Produto produto, int quantidade)
        {
            Produto = produto ?? throw new ArgumentNullException(nameof(produto));
            ProdutoId = produto.Id;
            Quantidade = quantidade;
        }
    }
}
