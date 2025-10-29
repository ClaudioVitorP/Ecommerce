using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Estoque_Domain.Entities
{
    public class Produto
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public decimal Preco { get; private set; }
        public int QuantidadeEmEstoque { get; private set; }
        public DateTime DataDeCadastro { get; private set; }

        //private Produto() { }

        public Produto(string nome, string descricao, decimal preco, int quantidadeEmEstoque)
        {
            Id = Guid.NewGuid();
            DataDeCadastro = DateTime.UtcNow;

            ValidaNome(nome);
            ValidaPreco(preco);
            ValidaQuantidadeEmEstoque(quantidadeEmEstoque);

            Nome = nome;
            Descricao = descricao ?? string.Empty;
            Preco = preco;
            QuantidadeEmEstoque = quantidadeEmEstoque;
        }

        public void DiminuiEstoque(int quantidade)
        {
            if (quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero", nameof(quantidade));

            if (QuantidadeEmEstoque < quantidade)
                throw new InvalidOperationException($"Estoque insuficiente. Quantidade disponível: {QuantidadeEmEstoque}, Solicitado: {quantidade}");

            QuantidadeEmEstoque -= quantidade;
        }

        public void AumentaEstoque(int quantidade) 
        {
            if (quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero", nameof(quantidade));

            QuantidadeEmEstoque += quantidade;  
        }

        public bool ValidaEstoque(int quantidadeSolicitada)
        {
            return QuantidadeEmEstoque >= quantidadeSolicitada;
        }

        private void ValidaNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome não pode estar vazio", nameof(nome));

            if (nome.Length > 100)
                throw new ArgumentException("O nome não pode ter mais de 100 caracteres", nameof(nome));
        }

        private void ValidaPreco(decimal preco)
        {
            if (preco <= 0)
                throw new ArgumentException("O preço deve ser maior que zero", nameof(preco));
        }

        private void ValidaQuantidadeEmEstoque(int quantidade)
        {
            if (quantidade < 0)
                throw new ArgumentException("A quantidade não pode ser negativa", nameof(quantidade));

            if (QuantidadeEmEstoque < quantidade)
                throw new InvalidOperationException("Estoque insuficiente");
        }
    }
}