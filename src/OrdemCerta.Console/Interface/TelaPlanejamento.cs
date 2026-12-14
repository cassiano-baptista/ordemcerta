using OrdemCerta.Aplicacao.Planejamento;
using OrdemCerta.Aplicacao.Priorizacao;
using OrdemCerta.Aplicacao.Servicos;
using OrdemCerta.Dominio;

namespace OrdemCerta.ConsoleApp.Interface;

internal sealed class TelaPlanejamento
{
    private readonly ServicoPlanejamento _planejamento;
    private IEstrategiaPriorizacao _estrategia = new PriorizacaoPorUrgencia();

    public TelaPlanejamento(ServicoPlanejamento planejamento)
    {
        _planejamento = planejamento;
    }

    public async Task ExibirAsync()
    {
        Console.WriteLine("Consultando as previsões reais para os serviços externos...");
        PlanejamentoOrdens planejamento = await _planejamento.GerarAsync(_estrategia);
        Console.WriteLine($"\nPlanejamento | {planejamento.Estrategia}");

        foreach (ItemPlanejamento item in planejamento.Itens)
        {
            ExibirItem(item);
        }

        ExibirResumo(planejamento);
    }

    private static void ExibirItem(ItemPlanejamento item)
    {
        ApresentacaoOrdens.Exibir(item.Ordem);

        if (item.Previsao is not null)
        {
            Console.WriteLine($"Probabilidade de chuva: {item.Previsao.ProbabilidadeChuva}%");
        }

        Console.WriteLine($"Recomendação: {Descrever(item.Avaliacao.Recomendacao)}");
        ExibirMotivo(item.Avaliacao);
    }

    private static void ExibirMotivo(AvaliacaoMeteorologica avaliacao)
    {
        if (avaliacao.Recomendacao == RecomendacaoMeteorologica.NaoDependeDoClima)
        {
            return;
        }

        Console.WriteLine($"Motivo: {avaliacao.Motivo}");
    }

    private static void ExibirResumo(PlanejamentoOrdens planejamento)
    {
        string recomendacoes = string.Join(" | ", planejamento.Itens
            .GroupBy(item => item.Avaliacao.Recomendacao)
            .Select(grupo => $"{Descrever(grupo.Key)}: {grupo.Count()}"));
        Console.WriteLine($"\nResumo: {planejamento.Itens.Count} ordens avaliadas");
        Console.WriteLine(recomendacoes);
    }

    public Task AlterarEstrategiaAsync()
    {
        IEstrategiaPriorizacao[] estrategias = [new PriorizacaoPorUrgencia(), new PriorizacaoPorPrazo()];
        int escolha = LeituraConsole.Escolher("Estratégia:", estrategias.Select(valor => valor.Nome).ToArray());
        _estrategia = estrategias[escolha];
        Console.WriteLine($"Estratégia selecionada: {_estrategia.Nome}. Gere o planejamento para ver a ordenação.");
        return Task.CompletedTask;
    }

    private static string Descrever(RecomendacaoMeteorologica recomendacao)
    {
        return recomendacao switch
        {
            RecomendacaoMeteorologica.NaoDependeDoClima => "Independe da chuva",
            RecomendacaoMeteorologica.ManterProgramacao => "Manter programação",
            RecomendacaoMeteorologica.Reagendar => "Reagendar",
            RecomendacaoMeteorologica.ReavaliarPeloGestor => "Reavaliar pelo gestor",
            _ => "Pendente"
        };
    }
}
