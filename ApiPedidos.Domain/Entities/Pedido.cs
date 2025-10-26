namespace ApiPedidos.Domain.Entities
{
    public class Pedido
    {
        public int Id { get; private set; }
        public DateTime DataCriacao { get; private set; } = DateTime.UtcNow;
        public bool IsFechado { get; private set; } = false;
        public ICollection<ItemPedido> Itens { get; private set; } = new List<ItemPedido>();

        public Pedido() { }

        public void AdicionarProduto(Produto produto, int quantidade)
        {
            if (IsFechado)
                throw new InvalidOperationException("Não é possível adicionar produtos a um pedido fechado.");

            Itens.Add(new ItemPedido(produto, quantidade));
        }

        public void RemoverProduto(int produtoId)
        {
            if (IsFechado)
                throw new InvalidOperationException("Não é possível remover produtos de um pedido fechado.");

            var item = Itens.FirstOrDefault(i => i.ProdutoId == produtoId);
            if (item != null)
                Itens.Remove(item);
        }

        public void Fechar()
        {
            if (!Itens.Any())
                throw new InvalidOperationException("Não é possível fechar um pedido sem produtos.");

            IsFechado = true;
        }
    }
}
