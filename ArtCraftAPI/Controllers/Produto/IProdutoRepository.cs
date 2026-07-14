using ArtCraftAPI.DTOs;

namespace ArtCraftAPI.Repositories
{
    public interface IProdutoRepository
    {
        Task<IEnumerable<ProdutoDTO>> GetAllAsync();
        Task<ProdutoDTO?> GetByIdAsync(int id);
        Task<ProdutoDTO> CreateAsync(ProdutoDTO produto);
        Task<ProdutoDTO?> UpdateAsync(ProdutoDTO produto);
        Task<bool> DeleteAsync(int id);
    }
}