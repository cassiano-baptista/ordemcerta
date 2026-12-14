namespace OrdemCerta.Dominio.Ordens;

public sealed class OrdemServicoInterna : OrdemServico
{
    public override TipoServico Tipo => TipoServico.Interno;

    public override bool NecessitaPrevisao => false;

    public OrdemServicoInterna(DadosOrdemServico dados) : base(dados)
    {
    }

    public override AvaliacaoMeteorologica AvaliarMeteorologia(ResultadoPrevisao resultado)
    {
        return new AvaliacaoMeteorologica(RecomendacaoMeteorologica.NaoDependeDoClima,
            "Serviço interno: a avaliação independe da previsão de chuva.");
    }
}
