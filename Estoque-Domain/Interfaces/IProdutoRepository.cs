using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Estoque_Domain.Entities;

namespace Estoque_Domain.Interfaces
{
    public interface IProdutoRepository
    {
        Task<Produto?> GetByIdAsync(Guid id);
        Task<IEnumerable<Produto>> GetAllAsync();
        Task<Produto> AddAsync(Produto produto);
        Task UpdateAsync(Produto produto);
        Task<bool> VerificarDisponibilidadeAsync(Guid produtoId, int quantidade);
        Task<bool> DeleteAsync(Guid id);
    }
}