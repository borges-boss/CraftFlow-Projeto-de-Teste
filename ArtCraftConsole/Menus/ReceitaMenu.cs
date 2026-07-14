using System;
using System.Threading.Tasks;
using ArtCraftConsole.DTOs;
using ArtCraftConsole.Enums;
using ArtCraftConsole.Helpers;
using ArtCraftConsole.Services;
using ArtCraftConsole.Views;

namespace ArtCraftConsole.Menus;

public class ReceitaMenu
{
    private readonly ReceitaService _receitaService;

    public ReceitaMenu(ReceitaService receitaService)
    {
        _receitaService = receitaService;
    }

    public async Task IniciarAsync()
    {
        bool continuar = true;
        while (continuar)
        {
            ConsoleHelper.ExibirCabecalho("Módulo de Receitas");
            Console.WriteLine("1. Listar Receitas");
            Console.WriteLine("2. Cadastrar Nova Receita");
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
        var dados = await _receitaService.ObterTodasAsync();
        if (dados != null)
        {
            ReceitaView.ExibirLista(dados);
        }
        else
        {
            ConsoleHelper.ExibirErro("Não foi possível carregar os dados da API.");
        }
        ConsoleHelper.Pausar();
    }

    private async Task CadastrarAsync()
    {
        ConsoleHelper.ExibirCabecalho("Cadastro de Receita");

        var receita = new ReceitaDTO();

        Console.WriteLine("--- Adicionando Ingredientes ---");
        bool adicionandoItens = true;

        while (adicionandoItens)
        {
            var item = new ReceitaItemDTO();

            item.IngredienteId = (int)ConsoleHelper.ReadDecimal("ID do Ingrediente");
            item.Quantidade = ConsoleHelper.ReadDecimal("Quantidade utilizada");
            item.Unidade = ConsoleHelper.ReadEnum<UnidadeMedida>("Unidade de Medida");

            receita.Itens.Add(item);
            ConsoleHelper.ExibirSucesso("Item adicionado à receita localmente!");

            adicionandoItens = ConsoleHelper.ConfirmarAcao("\nDeseja adicionar mais um ingrediente a esta receita?");
            Console.WriteLine();
        }

        receita.Observacoes = ConsoleHelper.ReadString("Observações (opcional)");

        if (ConsoleHelper.ConfirmarAcao("\nFinalizar e salvar a receita no sistema?"))
        {
            var sucesso = await _receitaService.AdicionarAsync(receita);
            if (sucesso)
                ConsoleHelper.ExibirSucesso("Receita cadastrada com sucesso!");
            else
                ConsoleHelper.ExibirErro("Falha ao comunicar com a API ou dados inválidos.");
        }

        ConsoleHelper.Pausar();
    }
}