using OrdemCerta.Dominio;
using OrdemCerta.Dominio.Fabricas;
using OrdemCerta.Dominio.Ordens;
using OrdemCerta.Testes.Apoio;

namespace OrdemCerta.Testes.Dominio;

public sealed class AvaliacaoMeteorologicaTestes
{
    [Theory]
    [InlineData(0)]
    [InlineData(60)]
    [InlineData(100)]
    public void OrdemInternaIndependeDaChuva(int probabilidadeChuva)
    {
        OrdemServico ordem = new OrdemInternaFactory().Criar(DadosTeste.Dados);

        AvaliacaoMeteorologica avaliacao = ordem.AvaliarMeteorologia(DadosTeste.Previsao(probabilidadeChuva));

        Assert.Equal(RecomendacaoMeteorologica.NaoDependeDoClima, avaliacao.Recomendacao);
    }

    [Fact]
    public void OrdemInternaIndependeDaDisponibilidadeDaPrevisao()
    {
        OrdemServico ordem = new OrdemInternaFactory().Criar(DadosTeste.Dados);
        var resultado = ResultadoPrevisao.Indisponivel("Sem rede.");

        Assert.Equal(RecomendacaoMeteorologica.NaoDependeDoClima,
            ordem.AvaliarMeteorologia(resultado).Recomendacao);
    }

    [Theory]
    [InlineData(PrioridadeServico.Baixa)]
    [InlineData(PrioridadeServico.Normal)]
    [InlineData(PrioridadeServico.Alta)]
    public void ChuvaAbaixoDoLimiteMantemProgramacao(PrioridadeServico prioridade)
    {
        OrdemServico ordem = DadosTeste.CriarOrdem(prioridade, 1);

        AvaliacaoMeteorologica avaliacao = ordem.AvaliarMeteorologia(DadosTeste.Previsao(59));

        Assert.Equal(RecomendacaoMeteorologica.ManterProgramacao, avaliacao.Recomendacao);
    }

    [Theory]
    [InlineData(PrioridadeServico.Baixa, 60)]
    [InlineData(PrioridadeServico.Normal, 60)]
    [InlineData(PrioridadeServico.Baixa, 100)]
    [InlineData(PrioridadeServico.Normal, 100)]
    public void ChuvaNoLimiteOuAcimaRecomendaReagendamento(PrioridadeServico prioridade, int probabilidadeChuva)
    {
        OrdemServico ordem = DadosTeste.CriarOrdem(prioridade, 1);

        AvaliacaoMeteorologica avaliacao = ordem.AvaliarMeteorologia(DadosTeste.Previsao(probabilidadeChuva));

        Assert.Equal(RecomendacaoMeteorologica.Reagendar, avaliacao.Recomendacao);
        Assert.Equal(DadosTeste.Data, ordem.Periodo.DataProgramada);
    }

    [Theory]
    [InlineData(60)]
    [InlineData(100)]
    public void AltaPrioridadeComChuvaNoLimiteOuAcimaExigeReavaliacao(int probabilidadeChuva)
    {
        OrdemServico ordem = DadosTeste.CriarOrdem(PrioridadeServico.Alta, 1);

        Assert.Equal(RecomendacaoMeteorologica.ReavaliarPeloGestor,
            ordem.AvaliarMeteorologia(DadosTeste.Previsao(probabilidadeChuva)).Recomendacao);
    }

    [Fact]
    public void SemPrevisaoMantemAvaliacaoPendenteComMotivo()
    {
        OrdemServico ordem = DadosTeste.CriarOrdem(PrioridadeServico.Normal, 1);
        var resultado = ResultadoPrevisao.Indisponivel("Data fora do horizonte.");

        AvaliacaoMeteorologica avaliacao = ordem.AvaliarMeteorologia(resultado);

        Assert.Equal(RecomendacaoMeteorologica.Pendente, avaliacao.Recomendacao);
        Assert.Equal(resultado.Motivo, avaliacao.Motivo);
    }

    [Fact]
    public void PrevisaoDeOutraDataNaoPodeFundamentarRecomendacao()
    {
        OrdemServico ordem = DadosTeste.CriarOrdem(PrioridadeServico.Normal, 1);
        var resultado = ResultadoPrevisao.Disponivel(new PrevisaoMeteorologica(DadosTeste.Data.AddDays(1), 0));

        Assert.Equal(RecomendacaoMeteorologica.Pendente, ordem.AvaliarMeteorologia(resultado).Recomendacao);
    }
}
