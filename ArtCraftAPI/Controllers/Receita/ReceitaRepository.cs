using ArtCraftAPI.Data;
using ArtCraftAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ArtCraftAPI.Repositories
{
    public class ReceitaRepository : IReceitaRepository
    {
        private readonly AppDbContext _context;

        public ReceitaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ReceitaDTO>> GetAllAsync()
        {
            return await _context.Receitas
                .Include(r => r.Itens)
                    .ThenInclude(i => i.Ingrediente)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ReceitaDTO?> GetByIdAsync(int id)
        {
            return await _context.Receitas
                .Include(r => r.Itens)
                    .ThenInclude(i => i.Ingrediente)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<ReceitaDTO> CreateAsync(ReceitaDTO receita)
        {
            _context.Receitas.Add(receita);

            await _context.SaveChangesAsync();

            return receita;
        }

        public async Task<ReceitaDTO?> UpdateAsync(ReceitaDTO receita)
        {
            _context.Receitas.Update(receita);

            await _context.SaveChangesAsync();

            return receita;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var receita = await _context.Receitas.FindAsync(id);

            if (receita == null)
                return false;

            _context.Receitas.Remove(receita);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}