
using ArtCraftConsole.Menus;
using ArtCraftConsole.Services;

namespace ArtCraftConsole;

class Program
{
    static async Task Main(string[] args)
    {
        string apiBaseUrl = "https://localhost:5289/";
        var apiClient = new ApiClient(apiBaseUrl);

        var menuPrincipal = new MenuPrincipal(apiClient);
        await menuPrincipal.IniciarAsync();
    }
}