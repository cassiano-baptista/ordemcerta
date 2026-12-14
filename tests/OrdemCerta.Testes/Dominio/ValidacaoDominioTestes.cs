using OrdemCerta.Dominio;
using OrdemCerta.Dominio.Fabricas;
using OrdemCerta.Testes.Apoio;

namespace OrdemCerta.Testes.Dominio;

public sealed class ValidacaoDominioTestes
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void DescricaoObrigatoria(string? descricao)
    {
        DadosOrdemServico dados = DadosTeste.Dados with { Descricao = descricao! };

        Assert.ThrowsAny<ArgumentException>(() => new OrdemInternaFactory().Criar(dados));
    }

    [Fact]
    public void PrioridadeDevePertencerAoEnumerador()
    {
        DadosOrdemServico dados = DadosTeste.Dados with { Prioridade = (PrioridadeServico)99 };

        Assert.Throws<ArgumentOutOfRangeException>(() => new OrdemExternaFactory().Criar(dados));
    }

    [Fact]
    public void LocalidadeObrigatoria()
    {
        DadosOrdemServico dados = DadosTeste.Dados with { Localidade = null! };

        Assert.Throws<ArgumentNullException>(() => new OrdemExternaFactory().Criar(dados));
    }

    [Fact]
    public void PeriodoObrigatorio()
    {
        DadosOrdemServico dados = DadosTeste.Dados with { Periodo = null! };

        Assert.Throws<ArgumentNullException>(() => new OrdemInternaFactory().Criar(dados));
    }

    [Fact]
    public void PrazoNaoPodeAntecederDataProgramada()
    {
        Assert.Throws<ArgumentException>(() => new PeriodoAtendimento(DadosTeste.Data, DadosTeste.Data.AddDays(-1)));
    }

    [Fact]
    public void DataProgramadaNaoPodeSerValorPadrao()
    {
        Assert.Throws<ArgumentException>(() => new PeriodoAtendimento(default, DadosTeste.Data));
    }

    [Fact]
    public void PrazoPodeCoincidirComDataProgramada()
    {
        var periodo = new PeriodoAtendimento(DadosTeste.Data, DadosTeste.Data);

        Assert.Equal(periodo.DataProgramada, periodo.Prazo);
    }

    [Theory]
    [InlineData(91, 0)]
    [InlineData(-91, 0)]
    [InlineData(0, 181)]
    [InlineData(0, -181)]
    [InlineData(double.NaN, 0)]
    [InlineData(0, double.PositiveInfinity)]
    public void CoordenadasDevemSerFinitasEDentroDosLimites(double latitude, double longitude)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Coordenadas(latitude, longitude));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void ProbabilidadeDeveSerPercentualValido(int probabilidadeChuva)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new PrevisaoMeteorologica(DadosTeste.Data, probabilidadeChuva));
    }
}
