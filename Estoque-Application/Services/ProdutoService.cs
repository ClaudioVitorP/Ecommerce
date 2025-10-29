using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Estoque_Application.DTOs;
using Estoque_Application.Interfaces;
using Estoque_Domain.Entities;
using Estoque_Domain.Interfaces;

namespace Estoque_Application.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProdutoDTO> CriarProdutoAsync(CreateProdutoDTO dto)
        {
            var produto = new Produto(dto.Nome, dto.Descricao, dto.Preco, dto.QuantidadeEmEstoque);
            var produtoSalvo = await _repository.AddAsync(produto);
            var produtoDTO = ToDTO(produtoSalvo);

            return produtoDTO;

        }

        public async Task<IEnumerable<ProdutoDTO>> ObterTodosProdutosAsync()
        {
            var produtos = await _repository.GetAllAsync();
            return produtos.Select(p => ToDTO(p));
        }

        public async Task AtualizarEstoqueAsync(Guid produtoId, int quantidade)
        {
            var produto = await _repository.GetByIdAsync(produtoId);
            
            if (produto == null)
                throw new InvalidOperationException($"Produto com ID {produtoId} não encontrado");
            
            if (quantidade > 0)
            {
                produto.AumentaEstoque(quantidade);
            }
            else if (quantidade < 0)
            {
                produto.DiminuiEstoque(Math.Abs(quantidade));
            }
            else
            {
                throw new ArgumentException("Quantidade não pode ser zero", nameof(quantidade));
            }
            
            await _repository.UpdateAsync(produto);
        }

        public async Task<bool> VerificarDisponibilidadeAsync(Guid produtoId, int quantidade)
        {
            return await _repository.VerificarDisponibilidadeAsync(produtoId, quantidade);
        }

        private ProdutoDTO ToDTO(Produto produto)
        {
            return new ProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Preco = produto.Preco,
                QuantidadeEmEstoque = produto.QuantidadeEmEstoque,
                DataDeCadastro = produto.DataDeCadastro
            };
        }

        public Task<ProdutoDTO?> ObterProdutoPorIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}