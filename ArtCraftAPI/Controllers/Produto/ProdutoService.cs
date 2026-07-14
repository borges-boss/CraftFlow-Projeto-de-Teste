using ArtCraftAPI.Controllers.Produto.ArtCraftAPI.Services;
using ArtCraftAPI.DTOs;
using ArtCraftAPI.Repositories;

namespace ArtCraftAPI.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProdutoDTO>> GetAllAsync()
        {
            var produtos = await _repository.GetAllAsync();

            return produtos.Select(MapToDTO);
        }

        public async Task<ProdutoDTO?> GetByIdAsync(int id)
        {
            var produto = await _repository.GetByIdAsync(id);

            if (produto == null)
                return null;

            return MapToDTO(produto);
        }

        public async Task<ProdutoDTO> CreateAsync(ProdutoDTO dto)
        {
            return await _repository.CreateAsync(dto);
        }

        public async Task<ProdutoDTO?> UpdateAsync(ProdutoDTO dto)
        {
            return await _repository.UpdateAsync(dto);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<bool> AtivarAsync(int id)
        {
            var produto = await _repository.GetByIdAsync(id);

            if (produto == null)
                return false;

            produto.Ativo = true;

            await _repository.UpdateAsync(produto);

            return true;
        }

        public async Task<bool> DesativarAsync(int id)
        {
            var produto = await _repository.GetByIdAsync(id);

            if (produto == null)
                return false;

            produto.Ativo = false;

            await _repository.UpdateAsync(produto);

            return true;
        }

        private static ProdutoDTO MapToDTO(ProdutoDTO produto)
        {
            return new ProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                SKU = produto.SKU,
                Categoria = produto.Categoria,
                Descricao = produto.Descricao,
                Imagem = produto.Imagem,
                PesoLiquido = produto.PesoLiquido,
                Preco = produto.Preco,
                Ativo = produto.Ativo
            };
        }

        private static ProdutoDTO MapToEntity(ProdutoDTO dto)
        {
            return new ProdutoDTO
            {
                Id = dto.Id,
                Nome = dto.Nome,
                SKU = dto.SKU,
                Categoria = dto.Categoria,
                Descricao = dto.Descricao,
                Imagem = dto.Imagem,
                PesoLiquido = dto.PesoLiquido,
                Preco = dto.Preco,
                Ativo = dto.Ativo
            };
        }
    }
}