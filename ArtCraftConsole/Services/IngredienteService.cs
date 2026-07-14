using ArtCraftConsole.DTOs;

namespace ArtCraftConsole.Services;

public class IngredienteService
{
    private readonly ApiClient _apiClient;
    private const string Endpoint = "api/Ingrediente";

    public IngredienteService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IEnumerable<IngredienteDTO>?> ObterTodosAsync()
    {
        return await _apiClient.GetAsync<IEnumerable<IngredienteDTO>>(Endpoint);
    }

    public async Task<bool> AdicionarAsync(IngredienteDTO ingrediente)
    {
        return await _apiClient.PostAsync(Endpoint, ingrediente);
    }
}