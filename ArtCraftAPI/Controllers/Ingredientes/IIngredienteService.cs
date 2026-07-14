using ArtCraftAPI.DTOs;

namespace ArtCraftAPI.Services
{
    public interface IIngredienteService
    {
        Task<IEnumerable<IngredienteDTO>> GetAllAsync();
        Task<IngredienteDTO?> GetByIdAsync(int id);
        Task<IngredienteDTO> CreateAsync(IngredienteDTO dto);
        Task<IngredienteDTO?> UpdateAsync(int id, IngredienteDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}