namespace OrdemCerta.Dominio;

public sealed class AvaliadorChuva
{
    public const int LimiteProbabilidadeChuva = 60;

    public AvaliacaoMeteorologica Avaliar(PrioridadeServico prioridade, ResultadoPrevisao resultado)
    {
        if (resultado.Previsao is null)
        {
            return new AvaliacaoMeteorologica(RecomendacaoMeteorologica.Pendente, resultado.Motivo);
        }

        int probabilidadeChuva = resultado.Previsao.ProbabilidadeChuva;

        if (probabilidadeChuva < LimiteProbabilidadeChuva)
        {
            return new AvaliacaoMeteorologica(RecomendacaoMeteorologica.ManterProgramacao,
                $"Probabilidade abaixo do limite acadêmico de {LimiteProbabilidadeChuva}%.");
        }

        if (prioridade == PrioridadeServico.Alta)
        {
            return new AvaliacaoMeteorologica(RecomendacaoMeteorologica.ReavaliarPeloGestor,
                $"Limite acadêmico de {LimiteProbabilidadeChuva}% atingido em serviço de prioridade alta.");
        }

        return new AvaliacaoMeteorologica(RecomendacaoMeteorologica.Reagendar,
            $"Probabilidade igual ou superior ao limite acadêmico de {LimiteProbabilidadeChuva}%.");
    }
}
