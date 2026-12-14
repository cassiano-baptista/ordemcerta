using System.Globalization;

namespace OrdemCerta.ConsoleApp.Interface;

internal static class LeituraConsole
{
    public static string LerTexto(string mensagem)
    {
        string texto = LerResposta(mensagem).Trim();

        while (texto.Length == 0)
        {
            Console.WriteLine("Informe um texto não vazio.");
            texto = LerResposta(mensagem).Trim();
        }

        return texto;
    }

    public static int Escolher(string titulo, IReadOnlyList<string> opcoes)
    {
        Console.WriteLine(titulo);

        for (int indice = 0; indice < opcoes.Count; indice++)
        {
            Console.WriteLine($"{indice + 1}. {opcoes[indice]}");
        }

        return LerOpcao(opcoes.Count, false) - 1;
    }

    public static int LerOpcao(int maiorOpcao, bool permiteZero)
    {
        int menorOpcao = permiteZero ? 0 : 1;
        int opcao = LerNumero();

        while (opcao < menorOpcao || opcao > maiorOpcao)
        {
            Console.WriteLine($"Informe uma opção entre {menorOpcao} e {maiorOpcao}.");
            opcao = LerNumero();
        }

        return opcao;
    }

    public static DateOnly LerData(string mensagem, DateOnly menorData)
    {
        DateOnly? data = LerDataValida(mensagem);

        while (data is null || data < menorData)
        {
            Console.WriteLine($"Informe uma data válida a partir de {menorData:dd/MM/yyyy}.");
            data = LerDataValida(mensagem);
        }

        return data.Value;
    }

    private static int LerNumero()
    {
        string texto = LerResposta("Opção: ");
        return int.TryParse(texto, out int opcao) ? opcao : -1;
    }

    private static DateOnly? LerDataValida(string mensagem)
    {
        string texto = LerResposta($"{mensagem} (dd/MM/aaaa): ");
        bool dataValida = DateOnly.TryParseExact(texto, "dd/MM/yyyy", CultureInfo.GetCultureInfo("pt-BR"),
            DateTimeStyles.None, out DateOnly data);
        return dataValida ? data : null;
    }

    private static string LerResposta(string mensagem)
    {
        Console.Write(mensagem);
        return LerLinha();
    }

    public static string LerLinha()
    {
        return Console.ReadLine() ?? throw new EndOfStreamException("Entrada encerrada.");
    }
}
