using System.Globalization;
using System.Net;
using OrdemCerta.Dominio;
using OrdemCerta.Infraestrutura.OpenMeteo;
using OrdemCerta.Testes.Apoio;

namespace OrdemCerta.Testes.Infraestrutura;

public sealed class MeteorologiaAdapterTestes
{
    [Fact]
    public async Task SelecionaProbabilidadeDaDataProgramadaEmVezDoPrimeiroDia()
    {
        const string json = """
            {"daily":{"time":["2030-01-09","2030-01-10"],"precipitation_probability_max":[10,65]}}
            """;
        using var manipulador = new HttpSimulado(json);
        using var http = new HttpClient(manipulador);
        var adapter = new MeteorologiaOpenMeteoAdapter(new ClienteOpenMeteo(http));

        ResultadoPrevisao resultado = await adapter.ConsultarAsync(DadosTeste.Dados.Localidade, DadosTeste.Data);

        Assert.NotNull(resultado.Previsao);
        Assert.Equal(DadosTeste.Data, resultado.Previsao.Data);
        Assert.Equal(65, resultado.Previsao.ProbabilidadeChuva);
        string endereco = Assert.Single(manipulador.Enderecos).AbsoluteUri;
        Assert.Contains("daily=precipitation_probability_max", endereco);
        Assert.Contains("timezone=auto", endereco);
        Assert.Contains("forecast_days=16", endereco);
    }

    [Fact]
    public async Task DataForaDoHorizonteFicaIndisponivel()
    {
        const string json = """
            {"daily":{"time":["2030-01-09"],"precipitation_probability_max":[10]}}
            """;
        using var http = new HttpClient(new HttpSimulado(json));
        var adapter = new MeteorologiaOpenMeteoAdapter(new ClienteOpenMeteo(http));

        ResultadoPrevisao resultado = await adapter.ConsultarAsync(DadosTeste.Dados.Localidade, DadosTeste.Data);

        Assert.Null(resultado.Previsao);
        Assert.Contains("horizonte", resultado.Motivo);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("{\"daily\":{}}")]
    [InlineData("{\"daily\":{\"time\":[],\"precipitation_probability_max\":[]}}")]
    [InlineData("{\"daily\":{\"time\":[\"2030-01-10\"],\"precipitation_probability_max\":[]}}")]
    [InlineData("{\"daily\":{\"time\":[\"2030-01-10\"],\"precipitation_probability_max\":[null]}}")]
    [InlineData("{\"daily\":{\"time\":[\"2030-01-10\"],\"precipitation_probability_max\":[-1]}}")]
    [InlineData("{\"daily\":{\"time\":[\"2030-01-10\"],\"precipitation_probability_max\":[101]}}")]
    [InlineData("{\"daily\":{\"time\":[\"data inválida\"],\"precipitation_probability_max\":[10]}}")]
    [InlineData("<html>Falha</html>")]
    public async Task DadosInvalidosOuAusentesNaoGeramPrevisaoFicticia(string json)
    {
        using var http = new HttpClient(new HttpSimulado(json));
        var adapter = new MeteorologiaOpenMeteoAdapter(new ClienteOpenMeteo(http));

        ResultadoPrevisao resultado = await adapter.ConsultarAsync(DadosTeste.Dados.Localidade, DadosTeste.Data);

        Assert.Null(resultado.Previsao);
        Assert.False(string.IsNullOrWhiteSpace(resultado.Motivo));
    }

    [Fact]
    public async Task FalhaHttpDeixaAvaliacaoIndisponivel()
    {
        using var http = new HttpClient(new HttpSimulado(_ => new HttpResponseMessage(HttpStatusCode.BadGateway)));
        var adapter = new MeteorologiaOpenMeteoAdapter(new ClienteOpenMeteo(http));

        ResultadoPrevisao resultado = await adapter.ConsultarAsync(DadosTeste.Dados.Localidade, DadosTeste.Data);

        Assert.Null(resultado.Previsao);
        Assert.Contains("HTTP", resultado.Motivo);
    }

    [Fact]
    public async Task FalhaDeRedeDeixaAvaliacaoIndisponivel()
    {
        using var http = new HttpClient(new HttpSimulado(_ => throw new HttpRequestException("Falha de DNS")));
        var adapter = new MeteorologiaOpenMeteoAdapter(new ClienteOpenMeteo(http));

        ResultadoPrevisao resultado = await adapter.ConsultarAsync(DadosTeste.Dados.Localidade, DadosTeste.Data);

        Assert.Null(resultado.Previsao);
        Assert.Contains("rede", resultado.Motivo);
    }

    [Fact]
    public async Task TimeoutDeixaAvaliacaoIndisponivel()
    {
        using var http = new HttpClient(new HttpSimulado(_ => throw new TaskCanceledException()));
        var adapter = new MeteorologiaOpenMeteoAdapter(new ClienteOpenMeteo(http));

        ResultadoPrevisao resultado = await adapter.ConsultarAsync(DadosTeste.Dados.Localidade, DadosTeste.Data);

        Assert.Null(resultado.Previsao);
        Assert.Contains("tempo limite", resultado.Motivo);
    }

    [Fact]
    public async Task CoordenadasNaUrlUsamPontoMesmoComCulturaBrasileira()
    {
        CultureInfo culturaAnterior = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-BR");
            using var manipulador = new HttpSimulado("{}");
            using var http = new HttpClient(manipulador);
            await new MeteorologiaOpenMeteoAdapter(new ClienteOpenMeteo(http))
                .ConsultarAsync(DadosTeste.Dados.Localidade, DadosTeste.Data);

            string endereco = Assert.Single(manipulador.Enderecos).AbsoluteUri;
            Assert.Contains("latitude=-23.5475", endereco);
            Assert.Contains("longitude=-46.63611", endereco);
        }
        finally
        {
            CultureInfo.CurrentCulture = culturaAnterior;
        }
    }
}
