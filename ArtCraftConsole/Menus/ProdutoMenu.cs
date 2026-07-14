using System;
using System.Threading.Tasks;
using ArtCraftConsole.DTOs;
using ArtCraftConsole.Helpers;
using ArtCraftConsole.Services;
using ArtCraftConsole.Views;

namespace ArtCraftConsole.Menus;

public class ProdutoMenu
{
    private readonly ProdutoService _produtoService;

    public ProdutoMenu(ProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    public async Task IniciarAsync()
    {
        bool continuar = true;
        while (continuar)
        {
            ConsoleHelper.ExibirCabecalho("Módulo de Produtos");
            Console.WriteLine("1. Listar Produtos");
            Console.WriteLine("2. Cadastrar Novo Produto");
            Console.WriteLine("3. Alterar Status de Produto (Ativar/Desativar)");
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
                case "3":
                    await AlterarStatusAsync();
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
        var dados = await _produtoService.ObterTodosAsync();
        if (dados != null)
            ProdutoView.ExibirLista(dados);
        else
            ConsoleHelper.ExibirErro("Falha ao comunicar com a API.");

        ConsoleHelper.Pausar();
    }

    private async Task CadastrarAsync()
    {
        ConsoleHelper.ExibirCabecalho("Cadastro de Produto");

        var dto = new ProdutoDTO
        {
            Nome = ConsoleHelper.ReadString("Nome do Produto"),
            SKU = ConsoleHelper.ReadString("SKU (Código de Referência)"),
            Categoria = ConsoleHelper.ReadString("Categoria"),
            Descricao = ConsoleHelper.ReadString("Descrição"),
            Preco = ConsoleHelper.ReadDecimal("Preço de Venda"),
            PesoLiquido = ConsoleHelper.ReadDecimal("Peso Líquido"),
            Ativo = true
        };

        Console.WriteLine("\n[Vínculo de Receita]");
        int receitaId = (int)ConsoleHelper.ReadDecimal("Informe o ID da Receita vinculada a este produto");
        dto.Receita.Id = receitaId;

        if (ConsoleHelper.ConfirmarAcao("\nConfirma o cadastro deste produto?"))
        {
            var sucesso = await _produtoService.AdicionarAsync(dto);
            if (sucesso)
                ConsoleHelper.ExibirSucesso("Produto cadastrado com sucesso!");
            else
                ConsoleHelper.ExibirErro("Erro ao cadastrar. Verifique se o ID da Receita é válido na API.");
        }
        ConsoleHelper.Pausar();
    }

    private async Task AlterarStatusAsync()
    {
        ConsoleHelper.ExibirCabecalho("Alterar Status do Produto");

        int id = (int)ConsoleHelper.ReadDecimal("Informe o ID do Produto");
        string acao = ConsoleHelper.ReadString("Deseja (A)tivar ou (D)esativar?").ToUpper();

        if (acao == "A" || acao == "D")
        {
            bool ativar = acao == "A";
            var sucesso = await _produtoService.AlterarStatusAsync(id, ativar);

            if (sucesso)
                ConsoleHelper.ExibirSucesso($"Produto {(ativar ? "ativado" : "desativado")} com sucesso!");
            else
                ConsoleHelper.ExibirErro("Falha ao alterar status. Verifique se o ID existe.");
        }
        else
        {
            ConsoleHelper.ExibirErro("Opção inválida. Use A ou D.");
        }

        ConsoleHelper.Pausar();
    }
}