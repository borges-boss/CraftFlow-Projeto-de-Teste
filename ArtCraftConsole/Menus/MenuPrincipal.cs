using System;
using System.Threading.Tasks;
using ArtCraftConsole.Helpers;
using ArtCraftConsole.Services;

namespace ArtCraftConsole.Menus;

public class MenuPrincipal
{
    private readonly ApiClient _apiClient;

    public MenuPrincipal(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task IniciarAsync()
    {
        bool continuar = true;
        while (continuar)
        {
            ConsoleHelper.ExibirCabecalho("ArtCraft ERP - Menu Principal");
            Console.WriteLine("1. Módulo de Ingredientes");
            Console.WriteLine("2. Módulo de Receitas");
            Console.WriteLine("3. Módulo de Produtos");
            Console.WriteLine("0. Sair do Sistema");
            Console.WriteLine();

            var opcao = ConsoleHelper.ReadString("Escolha uma opção");

            switch (opcao)
            {
                case "1":
                    var ingredienteService = new IngredienteService(_apiClient);
                    var ingredienteMenu = new IngredienteMenu(ingredienteService);
                    await ingredienteMenu.IniciarAsync();
                    break;
                case "2":
                    var receitaService = new ReceitaService(_apiClient);
                    var receitaMenu = new ReceitaMenu(receitaService);
                    await receitaMenu.IniciarAsync();
                    break;
                case "3":
                    var produtoService = new ProdutoService(_apiClient);
                    var produtoMenu = new ProdutoMenu(produtoService);
                    await produtoMenu.IniciarAsync();
                    break;
                case "0":
                    continuar = false;
                    break;
                default:
                    ConsoleHelper.ExibirErro("Opção inválida! Tente novamente.");
                    ConsoleHelper.Pausar();
                    break;
            }
        }
    }
}