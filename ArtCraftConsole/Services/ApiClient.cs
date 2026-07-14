using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ArtCraftConsole.Services;

public class ApiClient
{
    private readonly HttpClient _httpClient;

    public ApiClient(string baseUrl)
    {
        _httpClient = new HttpClient { BaseAddress = new System.Uri(baseUrl) };
    }

    public async Task<T?> GetAsync<T>(string endpoint)
    {
        return await _httpClient.GetFromJsonAsync<T>(endpoint);
    }

    public async Task<bool> PostAsync<T>(string endpoint, T data)
    {
        var response = await _httpClient.PostAsJsonAsync(endpoint, data);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> PutAsync<T>(string endpoint, T data)
    {
        var response = await _httpClient.PutAsJsonAsync(endpoint, data);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(string endpoint)
    {
        var response = await _httpClient.DeleteAsync(endpoint);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> PatchAsync(string endpoint)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, endpoint);
        var response = await _httpClient.SendAsync(request);
        return response.IsSuccessStatusCode;
    }
}