using ApiPedidos.Domain.Entities;
using ApiPedidos.Domain.Exceptions;
using Xunit;

namespace ApiPedidos.Tests.Domain
{
    public class ProdutoTests
    {
        [Fact]
        public void Deve_Criar_Produto_Valido()
        {
            var produto = new Produto("Notebook", 3500m);

            Assert.Equal("Notebook", produto.Nome);
            Assert.Equal(3500m, produto.Preco);
        }

        [Fact]
        public void Deve_Lancar_Erro_Quando_Nome_For_Vazio()
        {
            var ex = Assert.Throws<DomainException>(() => new Produto("", 100m));

            Assert.Equal("O nome do produto é obrigatório.", ex.Message);
        }

        [Fact]
        public void Deve_Lancar_Erro_Quando_Preco_For_Menor_Ou_Igual_A_Zero()
        {
            var ex = Assert.Throws<DomainException>(() => new Produto("Mouse", 0m));

            Assert.Equal("O preço do produto deve ser maior que zero.", ex.Message);
        }
    }
}
