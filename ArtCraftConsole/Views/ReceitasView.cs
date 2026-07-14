using System;
using System.Collections.Generic;
using System.Linq;
using ArtCraftConsole.DTOs;
using ArtCraftConsole.Helpers;

namespace ArtCraftConsole.Views;

public static class ReceitaView
{
    public static void ExibirLista(IEnumerable<ReceitaDTO> receitas)
    {
        ConsoleHelper.ExibirCabecalho("Lista de Receitas Cadastradas");

        if (!receitas.Any())
        {
            Console.WriteLine("Nenhuma receita encontrada.");
            return;
        }

        foreach (var receita in receitas)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Receita ID: {receita.Id}");
            Console.ResetColor();

            if (!string.IsNullOrEmpty(receita.Observacoes))
                Console.WriteLine($"Obs: {receita.Observacoes}");

            Console.WriteLine("Ingredientes:");
            foreach (var item in receita.Itens)
            {
                string nomeIngrediente = item.Ingrediente != null ? item.Ingrediente.Nome : $"ID {item.IngredienteId}";
                Console.WriteLine($"  - {item.Quantidade} {item.Unidade} de {nomeIngrediente}");
            }
            Console.WriteLine(new string('-', 50));
        }
    }
}