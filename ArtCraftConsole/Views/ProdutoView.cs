using ArtCraftConsole.DTOs;
using ArtCraftConsole.Helpers;

namespace ArtCraftConsole.Views;

public static class ProdutoView
{
    public static void ExibirLista(IEnumerable<ProdutoDTO> produtos)
    {
        ConsoleHelper.ExibirCabecalho("Catálogo de Produtos");

        if (!produtos.Any())
        {
            Console.WriteLine("Nenhum produto cadastrado no momento.");
            return;
        }

        Console.WriteLine($"{"ID".PadRight(4)} | {"SKU".PadRight(10)} | {"Nome".PadRight(20)} | {"Preço".PadRight(10)} | {"Status".PadRight(8)}");
        Console.WriteLine(new string('-', 65));

        foreach (var item in produtos)
        {
            string status = item.Ativo ? "Ativo" : "Inativo";

            if (!item.Ativo) Console.ForegroundColor = ConsoleColor.DarkGray;

            Console.WriteLine(
                $"{item.Id.ToString().PadRight(4)} | " +
                $"{Truncar(item.SKU, 10).PadRight(10)} | " +
                $"{Truncar(item.Nome, 20).PadRight(20)} | " +
                $"{item.Preco.ToString("C").PadRight(10)} | " +
                $"{status.PadRight(8)}");

            Console.ResetColor();
        }
        Console.WriteLine(new string('-', 65));
    }

    private static string Truncar(string valor, int tamanhoMaximo)
    {
        if (string.IsNullOrEmpty(valor)) return string.Empty;
        return valor.Length <= tamanhoMaximo ? valor : valor.Substring(0, tamanhoMaximo - 3) + "...";
    }
}