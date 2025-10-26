using ApiPedidos.Domain.Entities;
using Xunit;

namespace ApiPedidos.Tests.Domain
{
    public class ItemPedidoTests
    {
        [Fact]
        public void Deve_Criar_ItemPedido_Com_Sucesso()
        {
            var produto = new Produto("Cabo HDMI", 50m);

            var item = new ItemPedido(produto, 3);

            Assert.Equal(produto.Id, item.ProdutoId);
            Assert.Equal(3, item.Quantidade);
            Assert.Equal(produto, item.Produto);
        }

        [Fact]
        public void Deve_Criar_ItemPedido_Com_Quantidade_Padrao_1()
        {
            var produto = new Produto("Mousepad", 25m);

            var item = new ItemPedido(produto, 1);

            Assert.Equal(1, item.Quantidade);
        }

        [Fact]
        public void Deve_Manter_Relacao_Entre_Pedido_Produto_E_Item()
        {
            var produto = new Produto("Teclado Gamer", 300m);
            var pedido = new Pedido();

            pedido.AdicionarProduto(produto, 2);

            var item = pedido.Itens.First();
            Assert.Equal(produto.Id, item.ProdutoId);
            Assert.Equal(2, item.Quantidade);
            Assert.Equal(pedido.Itens.Count, 1);
        }
    }
}
