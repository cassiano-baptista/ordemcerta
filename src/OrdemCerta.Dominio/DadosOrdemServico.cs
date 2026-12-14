namespace OrdemCerta.Dominio;

public sealed record DadosOrdemServico
{
    public required string Descricao { get; init; }

    public required Localidade Localidade { get; init; }

    public required PrioridadeServico Prioridade { get; init; }

    public required PeriodoAtendimento Periodo { get; init; }
}
