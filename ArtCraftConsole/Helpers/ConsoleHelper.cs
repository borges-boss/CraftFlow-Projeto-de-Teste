using System;

namespace ArtCraftConsole.Helpers;

public static class ConsoleHelper
{
    public static void ExibirCabecalho(string titulo)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"  {titulo.ToUpper()}");
        Console.WriteLine(new string('=', 50));
        Console.ResetColor();
        Console.WriteLine();
    }

    public static void ExibirSucesso(string mensagem)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[SUCESSO] {mensagem}");
        Console.ResetColor();
    }

    public static void ExibirErro(string mensagem)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERRO] {mensagem}");
        Console.ResetColor();
    }

    public static string ReadString(string prompt)
    {
        Console.Write($"{prompt}: ");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            var input = Console.ReadLine()?.Trim();

            if (decimal.TryParse(input, out decimal resultado))
            {
                return resultado;
            }

            ExibirErro("Valor inválido. Digite um número decimal válido.");
        }
    }

    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (dd/mm/aaaa): ");
            var input = Console.ReadLine()?.Trim();

            if (DateTime.TryParse(input, out DateTime resultado))
            {
                return resultado;
            }

            ExibirErro("Data inválida. Utilize um formato de data válido (ex: 31/12/2026).");
        }
    }

    public static T ReadEnum<T>(string prompt) where T : struct, Enum
    {
        while (true)
        {
            Console.WriteLine($"{prompt}:");
            var valores = Enum.GetValues<T>();
            foreach (var valor in valores)
            {
                Console.WriteLine($"  {(int)(object)valor} - {valor}");
            }

            Console.Write("Escolha uma opção: ");
            var input = Console.ReadLine()?.Trim();

            if (Enum.TryParse<T>(input, true, out T resultado) && Enum.IsDefined(resultado))
            {
                return resultado;
            }

            ExibirErro("Opção inválida. Escolha um dos números listados acima.");
        }
    }

    public static bool ConfirmarAcao(string prompt = "Deseja confirmar esta ação?")
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write($"{prompt} (S/N): ");
        Console.ResetColor();
        var resposta = Console.ReadLine()?.Trim().ToUpper();
        return resposta == "S";
    }

    public static void Pausar()
    {
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }
}