using OrdemCerta.Dominio.Ordens;

namespace OrdemCerta.ConsoleApp.Interface;

internal static class ApresentacaoOrdens
{
    public static void Exibir(OrdemServico ordem)
    {
        string localidade = ordem.Localidade.Nome.Replace(" / ", " - ", StringComparison.Ordinal);
        string prioridade = ordem.Prioridade.ToString().ToLowerInvariant();
        Console.WriteLine("\n------------------------------------------------------------");
        Console.WriteLine($"{Identificar(ordem)} | {ordem.Descricao}");
        Console.WriteLine($"{localidade} | {ordem.Tipo} | Prioridade {prioridade}");
        Console.WriteLine($"Programação: {ordem.Periodo.DataProgramada:dd/MM/yyyy}"
            + $" | Prazo: {ordem.Periodo.Prazo:dd/MM/yyyy}");
    }

    public static string Identificar(OrdemServico ordem)
    {
        return $"OS-{ordem.Id:D4}";
    }
}
