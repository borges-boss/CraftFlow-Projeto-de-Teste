using System;
using System.Collections.Generic;
using ArtCraftConsole.DTOs;
using ArtCraftConsole.Helpers;

namespace ArtCraftConsole.Views;

public static class IngredienteView
{
    public static void ExibirLista(IEnumerable<IngredienteDTO> ingredientes)
    {
        ConsoleHelper.ExibirCabecalho("Lista de Ingredientes");

        Console.WriteLine($"{"ID".PadRight(4)} | {"Nome".PadRight(15)} | {"Categ.".PadRight(10)} | {"Fornecedor".PadRight(12)} | {"Preço".PadRight(8)} | {"Qtd".PadRight(6)} | {"Validade".PadRight(10)}");
        Console.WriteLine(new string('-', 85));

        foreach (var item in ingredientes)
        {
            string precoFormatado = item.Preco.ToString("C");
            string qtdFormatada = $"{item.Quantidade} {item.Unidade}";
            string validadeFormatada = item.Validade.ToString("dd/MM/yyyy");

            Console.WriteLine(
                $"{item.Id.ToString().PadRight(4)} | " +
                $"{Truncar(item.Nome, 15).PadRight(15)} | " +
                $"{Truncar(item.Categoria, 10).PadRight(10)} | " +
                $"{Truncar(item.Fornecedor, 12).PadRight(12)} | " +
                $"{precoFormatado.PadRight(8)} | " +
                $"{qtdFormatada.PadRight(6)} | " +
                $"{validadeFormatada.PadRight(10)}");
        }
        Console.WriteLine(new string('-', 85));
    }

    private static string Truncar(string valor, int tamanhoMaximo)
    {
        if (string.IsNullOrEmpty(valor)) return string.Empty;
        return valor.Length <= tamanhoMaximo ? valor : valor.Substring(0, tamanhoMaximo - 3) + "...";
    }
}