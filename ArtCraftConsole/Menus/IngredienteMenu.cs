using ArtCraftConsole.DTOs;
using ArtCraftConsole.Enums;
using ArtCraftConsole.Helpers;
using ArtCraftConsole.Services;
using ArtCraftConsole.Views;

namespace ArtCraftConsole.Menus;

public class IngredienteMenu
{
    private readonly IngredienteService _service;

    public IngredienteMenu(IngredienteService service)
    {
        _service = service;
    }

    public async Task IniciarAsync()
    {
        bool continuar = true;
        while (continuar)
        {
            ConsoleHelper.ExibirCabecalho("Módulo de Ingredientes");
            Console.WriteLine("1. Listar Ingredientes");
            Console.WriteLine("2. Cadastrar Novo Ingrediente");
            Console.WriteLine("0. Voltar ao Menu Principal");
            Console.WriteLine();

            var opcao = ConsoleHelper.ReadString("Escolha uma opção");

            switch (opcao)
            {
                case "1":
                    await ListarAsync();
                    break;
                case "2":
                    await CadastrarAsync();
                    break;
                case "0":
                    continuar = false;
                    break;
                default:
                    ConsoleHelper.ExibirErro("Opção inválida!");
                    ConsoleHelper.Pausar();
                    break;
            }
        }
    }

    private async Task ListarAsync()
    {
        try
        {
            var dados = await _service.ObterTodosAsync();
            if (dados != null)
            {
                IngredienteView.ExibirLista(dados);
            }
            else
            {
                ConsoleHelper.ExibirErro("Não foi possível carregar os dados da API.");
            }
            ConsoleHelper.Pausar();
        }
        catch (Exception)
        {
            ConsoleHelper.ExibirErro("Um erro ocorreu ao listar os ingredientes");
            ConsoleHelper.Pausar();
        }
    }

    private async Task CadastrarAsync()
    {
        try
        {
            ConsoleHelper.ExibirCabecalho("Cadastro de Ingrediente");

            var unidadeSelecionada = ConsoleHelper.ReadEnum<UnidadeMedida>("Unidade de Medida");

            var dto = new IngredienteDTO
            {
                Nome = ConsoleHelper.ReadString("Nome"),
                Categoria = ConsoleHelper.ReadString("Categoria"),
                Fornecedor = ConsoleHelper.ReadString("Fornecedor"),
                Preco = ConsoleHelper.ReadDecimal("Preço"),
                Quantidade = ConsoleHelper.ReadDecimal("Quantidade"),
                Unidade = unidadeSelecionada,
                Validade = ConsoleHelper.ReadDate("Validade")
            };

            if (ConsoleHelper.ConfirmarAcao("\nConfirma o cadastro deste ingrediente?"))
            {
                var sucesso = await _service.AdicionarAsync(dto);
                if (sucesso)
                    ConsoleHelper.ExibirSucesso("Ingrediente cadastrado com sucesso!");
                else
                    ConsoleHelper.ExibirErro("Falha ao comunicar com a API ou dados inválidos.");
            }
            ConsoleHelper.Pausar();
        } catch(Exception)
        {
            ConsoleHelper.ExibirErro("Um erro ocorreu ao fazer o cadastro, tente novamente mais tarde");
            ConsoleHelper.Pausar();
        }
    }
}