using ArtCraftAPI.DTOs;

namespace ArtCraftAPI.Repositories
{
    public interface IReceitaRepository
    {
        Task<IEnumerable<ReceitaDTO>> GetAllAsync();
        Task<ReceitaDTO?> GetByIdAsync(int id);
        Task<ReceitaDTO> CreateAsync(ReceitaDTO receita);
        Task<ReceitaDTO?> UpdateAsync(ReceitaDTO receita);
        Task<bool> DeleteAsync(int id);
    }
}