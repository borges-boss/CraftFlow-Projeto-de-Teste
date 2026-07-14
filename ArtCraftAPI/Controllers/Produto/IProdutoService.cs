namespace ArtCraftAPI.Controllers.Produto
{
    using global::ArtCraftAPI.DTOs;

    namespace ArtCraftAPI.Services
    {
        public interface IProdutoService
        {
            Task<IEnumerable<ProdutoDTO>> GetAllAsync();
            Task<ProdutoDTO?> GetByIdAsync(int id);
            Task<ProdutoDTO> CreateAsync(ProdutoDTO dto);
            Task<ProdutoDTO?> UpdateAsync(ProdutoDTO dto);
            Task<bool> DeleteAsync(int id);
            Task<bool> AtivarAsync(int id);
            Task<bool> DesativarAsync(int id);
        }
    }
}
