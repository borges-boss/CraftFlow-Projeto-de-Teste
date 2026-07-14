using System.Collections.Generic;
using System.Threading.Tasks;
using ArtCraftConsole.DTOs;

namespace ArtCraftConsole.Services;

public class ReceitaService
{
    private readonly ApiClient _apiClient;
    private const string Endpoint = "api/Receita";

    public ReceitaService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IEnumerable<ReceitaDTO>?> ObterTodasAsync()
    {
        return await _apiClient.GetAsync<IEnumerable<ReceitaDTO>>(Endpoint);
    }

    public async Task<bool> AdicionarAsync(ReceitaDTO receita)
    {
        return await _apiClient.PostAsync(Endpoint, receita);
    }
}