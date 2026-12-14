namespace OrdemCerta.Dominio.Ordens;

public abstract class OrdemServico
{
    private static long _ultimoIdentificador;

    public long Id { get; }

    public string Descricao { get; }

    public Localidade Localidade { get; }

    public PrioridadeServico Prioridade { get; }

    public PeriodoAtendimento Periodo { get; }

    public abstract TipoServico Tipo { get; }

    public abstract bool NecessitaPrevisao { get; }

    protected OrdemServico(DadosOrdemServico dados)
    {
        ArgumentNullException.ThrowIfNull(dados);
        ArgumentException.ThrowIfNullOrWhiteSpace(dados.Descricao);
        ArgumentNullException.ThrowIfNull(dados.Localidade);
        ArgumentNullException.ThrowIfNull(dados.Periodo);

        if (!Enum.IsDefined(dados.Prioridade))
        {
            throw new ArgumentOutOfRangeException(nameof(dados), "Prioridade inválida.");
        }

        Descricao = dados.Descricao.Trim();
        Localidade = dados.Localidade;
        Prioridade = dados.Prioridade;
        Periodo = dados.Periodo;
        Id = Interlocked.Increment(ref _ultimoIdentificador);
    }

    public abstract AvaliacaoMeteorologica AvaliarMeteorologia(ResultadoPrevisao resultado);
}
