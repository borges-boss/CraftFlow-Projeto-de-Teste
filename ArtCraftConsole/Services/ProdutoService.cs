using System.Collections.Generic;
using System.Threading.Tasks;
using ArtCraftConsole.DTOs;

namespace ArtCraftConsole.Services;

public class ProdutoService
{
    private readonly ApiClient _apiClient;
    private const string Endpoint = "api/Produto";

    public ProdutoService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IEnumerable<ProdutoDTO>?> ObterTodosAsync()
    {
        return await _apiClient.GetAsync<IEnumerable<ProdutoDTO>>(Endpoint);
    }

    public async Task<bool> AdicionarAsync(ProdutoDTO produto)
    {
        return await _apiClient.PostAsync(Endpoint, produto);
    }

    public async Task<bool> AtualizarAsync(int id, ProdutoDTO produto)
    {
        return await _apiClient.PutAsync($"{Endpoint}/{id}", produto);
    }

    public async Task<bool> AlterarStatusAsync(int id, bool ativar)
    {
        string acao = ativar ? "ativar" : "desativar";
        return await _apiClient.PatchAsync($"{Endpoint}/{id}/{acao}");
    }
}