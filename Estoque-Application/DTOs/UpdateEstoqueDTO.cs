using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Estoque_Application.DTOs
{
    public class UpdateEstoqueDTO
    {
        [Required]
        public Guid ProdutoId { get; set; }

        [Required]
        public int Quantidade { get; set; }
    }
}