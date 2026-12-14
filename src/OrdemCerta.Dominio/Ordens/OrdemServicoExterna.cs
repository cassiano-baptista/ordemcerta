namespace OrdemCerta.Dominio.Ordens;

public sealed class OrdemServicoExterna : OrdemServico
{
    private readonly AvaliadorChuva _avaliador = new();

    public override TipoServico Tipo => TipoServico.Externo;

    public override bool NecessitaPrevisao => true;

    public OrdemServicoExterna(DadosOrdemServico dados) : base(dados)
    {
    }

    public override AvaliacaoMeteorologica AvaliarMeteorologia(ResultadoPrevisao resultado)
    {
        if (resultado.Previsao is not null && resultado.Previsao.Data != Periodo.DataProgramada)
        {
            return new AvaliacaoMeteorologica(RecomendacaoMeteorologica.Pendente,
                "A previsão recebida não corresponde à data programada.");
        }

        return _avaliador.Avaliar(Prioridade, resultado);
    }
}
