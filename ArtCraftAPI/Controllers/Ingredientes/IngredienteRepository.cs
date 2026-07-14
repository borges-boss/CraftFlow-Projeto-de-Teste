using ArtCraftAPI.Data;
using ArtCraftAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ArtCraftAPI.Repositories
{
    public class IngredienteRepository : IIngredienteRepository
    {
        private readonly AppDbContext _context;

        public IngredienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<IngredienteDTO>> GetAllAsync()
        {
            return await _context.Ingredientes
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IngredienteDTO?> GetByIdAsync(int id)
        {
            return await _context.Ingredientes
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<IngredienteDTO> CreateAsync(IngredienteDTO ingrediente)
        {
            _context.Ingredientes.Add(ingrediente);

            await _context.SaveChangesAsync();

            return ingrediente;
        }

        public async Task<IngredienteDTO?> UpdateAsync(IngredienteDTO ingrediente)
        {
            _context.Ingredientes.Update(ingrediente);

            await _context.SaveChangesAsync();

            return ingrediente;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ingrediente = await _context.Ingredientes.FindAsync(id);

            if (ingrediente == null)
                return false;

            _context.Ingredientes.Remove(ingrediente);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}