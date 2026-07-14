using ArtCraftAPI.DTOs;

namespace ArtCraftAPI.Services
{
    public interface IReceitaService
    {
        Task<IEnumerable<ReceitaDTO>> GetAllAsync();
        Task<ReceitaDTO?> GetByIdAsync(int id);
        Task<ReceitaDTO> CreateAsync(ReceitaDTO dto);
        Task<ReceitaDTO?> UpdateAsync(int id, ReceitaDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}