using OrdemCerta.Aplicacao.Priorizacao;
using OrdemCerta.Dominio;
using OrdemCerta.Dominio.Ordens;
using OrdemCerta.Testes.Apoio;

namespace OrdemCerta.Testes.Aplicacao;

public sealed class PriorizacaoTestes
{
    [Fact]
    public void UrgenciaConsideraPrioridadeAntesDoPrazo()
    {
        OrdemServico baixa = DadosTeste.CriarOrdem(PrioridadeServico.Baixa, 0);
        OrdemServico alta = DadosTeste.CriarOrdem(PrioridadeServico.Alta, 5);
        OrdemServico normal = DadosTeste.CriarOrdem(PrioridadeServico.Normal, 1);

        IReadOnlyList<OrdemServico> resultado = new PriorizacaoPorUrgencia().Ordenar([baixa, normal, alta]);

        Assert.Equal(new[] { alta, normal, baixa }, resultado);
    }

    [Fact]
    public void UrgenciaDesempataPeloPrazoMaisProximo()
    {
        OrdemServico distante = DadosTeste.CriarOrdem(PrioridadeServico.Alta, 5);
        OrdemServico proxima = DadosTeste.CriarOrdem(PrioridadeServico.Alta, 1);

        IReadOnlyList<OrdemServico> resultado = new PriorizacaoPorUrgencia().Ordenar([distante, proxima]);

        Assert.Equal(new[] { proxima, distante }, resultado);
    }

    [Fact]
    public void PrazoConsideraDataAntesDaPrioridade()
    {
        OrdemServico baixa = DadosTeste.CriarOrdem(PrioridadeServico.Baixa, 0);
        OrdemServico alta = DadosTeste.CriarOrdem(PrioridadeServico.Alta, 5);

        IReadOnlyList<OrdemServico> resultado = new PriorizacaoPorPrazo().Ordenar([alta, baixa]);

        Assert.Equal(new[] { baixa, alta }, resultado);
    }

    [Fact]
    public void PrazoDesempataPelaMaiorPrioridade()
    {
        OrdemServico baixa = DadosTeste.CriarOrdem(PrioridadeServico.Baixa, 1);
        OrdemServico alta = DadosTeste.CriarOrdem(PrioridadeServico.Alta, 1);

        IReadOnlyList<OrdemServico> resultado = new PriorizacaoPorPrazo().Ordenar([baixa, alta]);

        Assert.Equal(new[] { alta, baixa }, resultado);
    }

    [Fact]
    public void EmpateCompletoPreservaOrdemDeEntradaNasDuasEstrategias()
    {
        OrdemServico primeira = DadosTeste.CriarOrdem(PrioridadeServico.Normal, 1);
        OrdemServico segunda = DadosTeste.CriarOrdem(PrioridadeServico.Normal, 1);
        OrdemServico[] entrada = [primeira, segunda];

        Assert.Equal(entrada, new PriorizacaoPorUrgencia().Ordenar(entrada));
        Assert.Equal(entrada, new PriorizacaoPorPrazo().Ordenar(entrada));
    }

    [Fact]
    public void EstrategiasAceitamColecaoVazia()
    {
        Assert.Empty(new PriorizacaoPorUrgencia().Ordenar([]));
        Assert.Empty(new PriorizacaoPorPrazo().Ordenar([]));
    }
}
