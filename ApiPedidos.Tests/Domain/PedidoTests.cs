using ApiPedidos.Domain.Entities;
using Xunit;

namespace ApiPedidos.Tests.Domain
{
    public class PedidoTests
    {
        [Fact]
        public void Deve_Adicionar_Produto_Ao_Pedido()
        {
            var pedido = new Pedido();
            var produto = new Produto("Mouse", 100m);

            pedido.AdicionarProduto(produto, 2);

            Assert.Single(pedido.Itens);
            Assert.Equal(2, pedido.Itens.First().Quantidade);
            Assert.Equal(produto.Id, pedido.Itens.First().ProdutoId);
        }

        [Fact]
        public void Deve_Remover_Produto_Do_Pedido()
        {
            var pedido = new Pedido();
            var produto = new Produto("Teclado", 150m);
            pedido.AdicionarProduto(produto, 1);

            pedido.RemoverProduto(produto.Id);

            Assert.Empty(pedido.Itens);
        }

        [Fact]
        public void Nao_Deve_Adicionar_Produto_Em_Pedido_Fechado()
        {
            var pedido = new Pedido();
            var produto = new Produto("Monitor", 500m);
            pedido.AdicionarProduto(produto, 1);
            pedido.Fechar();

            var ex = Assert.Throws<InvalidOperationException>(() =>
                pedido.AdicionarProduto(produto, 1));

            Assert.Equal("Não é possível adicionar produtos a um pedido fechado.", ex.Message);
        }

        [Fact]
        public void Nao_Deve_Fechar_Pedido_Sem_Itens()
        {
            var pedido = new Pedido();

            var ex = Assert.Throws<InvalidOperationException>(() => pedido.Fechar());

            Assert.Equal("Não é possível fechar um pedido sem produtos.", ex.Message);
        }

        [Fact]
        public void Deve_Fechar_Pedido_Com_Sucesso()
        {
            var pedido = new Pedido();
            var produto = new Produto("Mouse", 100m);
            pedido.AdicionarProduto(produto, 1);

            pedido.Fechar();

            Assert.True(pedido.IsFechado);
        }
    }
}
