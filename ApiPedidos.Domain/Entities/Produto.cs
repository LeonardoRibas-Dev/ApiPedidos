using ApiPedidos.Domain.Exceptions;

namespace ApiPedidos.Domain.Entities
{
    public class Produto
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }
        public decimal Preco { get; private set; }

        public Produto(string nome, decimal preco)
        {
            DefinirNome(nome);
            DefinirPreco(preco);
        }

        public void DefinirNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new DomainException("O nome do produto é obrigatório.");

            Nome = nome;
        }

        public void DefinirPreco(decimal preco)
        {
            if (preco <= 0)
                throw new DomainException("O preço do produto deve ser maior que zero.");

            Preco = preco;
        }
    }
}
