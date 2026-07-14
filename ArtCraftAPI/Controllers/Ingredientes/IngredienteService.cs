using ArtCraftAPI.DTOs;
using ArtCraftAPI.Repositories;

namespace ArtCraftAPI.Services
{
    public class IngredienteService : IIngredienteService
    {
        private readonly IIngredienteRepository _repository;

        public IngredienteService(IIngredienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<IngredienteDTO>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IngredienteDTO?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IngredienteDTO> CreateAsync(IngredienteDTO dto)
        {
            return await _repository.CreateAsync(dto);
        }

        public async Task<IngredienteDTO?> UpdateAsync(int id, IngredienteDTO dto)
        {
            var ingrediente = await _repository.GetByIdAsync(id);

            if (ingrediente == null)
                return null;

            ingrediente.Nome = dto.Nome;
            ingrediente.Categoria = dto.Categoria;
            ingrediente.Unidade = dto.Unidade;
            ingrediente.Fornecedor = dto.Fornecedor;
            ingrediente.Preco = dto.Preco;
            ingrediente.Quantidade = dto.Quantidade;
            ingrediente.Validade = dto.Validade;

            return await _repository.UpdateAsync(ingrediente);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}