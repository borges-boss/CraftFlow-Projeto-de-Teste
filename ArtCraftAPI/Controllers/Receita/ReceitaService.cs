using ArtCraftAPI.DTOs;
using ArtCraftAPI.Repositories;

namespace ArtCraftAPI.Services
{
    public class ReceitaService : IReceitaService
    {
        private readonly IReceitaRepository _repository;

        public ReceitaService(IReceitaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ReceitaDTO>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<ReceitaDTO?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<ReceitaDTO> CreateAsync(ReceitaDTO dto)
        {
            return await _repository.CreateAsync(dto);
        }

        public async Task<ReceitaDTO?> UpdateAsync(int id, ReceitaDTO dto)
        {
            var receita = await _repository.GetByIdAsync(id);

            if (receita == null)
                return null;

            receita.Observacoes = dto.Observacoes;

            receita.Itens.Clear();

            foreach (var item in dto.Itens)
            {
                receita.Itens.Add(item);
            }

            return await _repository.UpdateAsync(receita);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}