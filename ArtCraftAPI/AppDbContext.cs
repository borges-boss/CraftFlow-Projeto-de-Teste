using ArtCraftAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ArtCraftAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ProdutoDTO> Produtos => Set<ProdutoDTO>();
        public DbSet<IngredienteDTO> Ingredientes => Set<IngredienteDTO>();
        public DbSet<ReceitaDTO> Receitas => Set<ReceitaDTO>();
        public DbSet<ReceitaItemDTO> ReceitaItens => Set<ReceitaItemDTO>();
    }
}