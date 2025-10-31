using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Estoque_Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Estoque_Infrastructure.Data
{
    public class EstoqueDbContext : DbContext
    {
        public EstoqueDbContext(DbContextOptions<EstoqueDbContext> options) : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Produto>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Descricao)
                    .HasMaxLength(500);

                entity.Property(e => e.Preco)
                    .HasPrecision(18, 2)
                    .IsRequired();

                entity.Property(e => e.QuantidadeEmEstoque)
                    .IsRequired();

                entity.Property(e => e.DataDeCadastro)
                    .IsRequired();

                entity.ToTable("Produtos");
            });
        }
    }
}