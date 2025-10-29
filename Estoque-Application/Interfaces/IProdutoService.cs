using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Estoque_Application.DTOs;

namespace Estoque_Application.Interfaces
{
    public interface IProdutoService
    {
        Task<ProdutoDTO> CriarProdutoAsync(CreateProdutoDTO dto);
        Task<ProdutoDTO?> ObterProdutoPorIdAsync(Guid id);
        Task<IEnumerable<ProdutoDTO>> ObterTodosProdutosAsync();
        Task AtualizarEstoqueAsync(Guid produtoId, int quantidade);
        Task<bool> VerificarDisponibilidadeAsync(Guid produtoId, int quantidade);
    }
}