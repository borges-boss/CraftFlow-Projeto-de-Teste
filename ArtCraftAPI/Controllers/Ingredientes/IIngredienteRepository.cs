using ArtCraftAPI.DTOs;

namespace ArtCraftAPI.Repositories
{
    public interface IIngredienteRepository
    {
        Task<IEnumerable<IngredienteDTO>> GetAllAsync();
        Task<IngredienteDTO?> GetByIdAsync(int id);
        Task<IngredienteDTO> CreateAsync(IngredienteDTO ingrediente);
        Task<IngredienteDTO?> UpdateAsync(IngredienteDTO ingrediente);
        Task<bool> DeleteAsync(int id);
    }
}