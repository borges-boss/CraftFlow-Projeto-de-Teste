using ArtCraftAPI.Data;
using ArtCraftAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ArtCraftAPI.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProdutoDTO>> GetAllAsync()
        {
            return await _context.Produtos
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ProdutoDTO?> GetByIdAsync(int id)
        {
            return await _context.Produtos
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ProdutoDTO> CreateAsync(ProdutoDTO produto)
        {
            _context.Produtos.Add(produto);

            await _context.SaveChangesAsync();

            return produto;
        }

        public async Task<ProdutoDTO?> UpdateAsync(ProdutoDTO produto)
        {
            _context.Produtos.Update(produto);

            await _context.SaveChangesAsync();

            return produto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);

            if (produto == null)
                return false;

            _context.Produtos.Remove(produto);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}