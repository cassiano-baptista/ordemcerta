using System.Net;
using OrdemCerta.Aplicacao;
using OrdemCerta.Dominio;
using OrdemCerta.Infraestrutura.OpenMeteo;
using OrdemCerta.Testes.Apoio;

namespace OrdemCerta.Testes.Infraestrutura;

public sealed class LocalizacaoAdapterTestes
{
    [Fact]
    public async Task ConverteResultadosAmbiguosEPreservaCoordenadas()
    {
        const string json = """
            {"results":[
              {"name":"Bom Jesus","admin1":"Piauí","country_code":"BR","latitude":-9.07,"longitude":-44.36},
              {"name":"Bom Jesus","admin1":"Paraíba","country_code":"BR","latitude":-6.81,"longitude":-38.64}
            ]}
            """;
        using var manipulador = new HttpSimulado(json);
        using var http = new HttpClient(manipulador);
        var adapter = new LocalizacaoOpenMeteoAdapter(new ClienteOpenMeteo(http));

        IReadOnlyList<Localidade> localidades = await adapter.PesquisarAsync("Bom Jesus");

        Assert.Equal(2, localidades.Count);
        Assert.Equal("Bom Jesus / Piauí", localidades[0].Nome);
        Assert.Equal(-9.07, localidades[0].Coordenadas.Latitude);
        Assert.Equal(-44.36, localidades[0].Coordenadas.Longitude);
        Assert.Equal("Bom Jesus / Paraíba", localidades[1].Nome);
        string endereco = Assert.Single(manipulador.Enderecos).AbsoluteUri;
        Assert.Contains("countryCode=BR", endereco);
        Assert.Contains("language=pt", endereco);
        Assert.Contains("name=Bom%20Jesus", endereco);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"results\":[]}")]
    public async Task CidadeNaoEncontradaRetornaListaVazia(string json)
    {
        using var http = new HttpClient(new HttpSimulado(json));
        var adapter = new LocalizacaoOpenMeteoAdapter(new ClienteOpenMeteo(http));

        Assert.Empty(await adapter.PesquisarAsync("Cidade inexistente"));
    }

    [Theory]
    [InlineData("{\"results\":[null]}")]
    [InlineData("{\"results\":[{\"name\":\"Teste\",\"country_code\":\"BR\",\"latitude\":-23}]}")]
    [InlineData("{\"results\":[{\"name\":\"Teste\",\"country_code\":\"BR\",\"latitude\":99,\"longitude\":0}]}")]
    [InlineData("{\"results\":[{\"name\":\"Teste\",\"country_code\":\"PT\",\"latitude\":0,\"longitude\":0}]}")]
    [InlineData("<html>Falha</html>")]
    [InlineData("null")]
    public async Task RespostaInvalidaProduzFalhaExplicita(string json)
    {
        using var http = new HttpClient(new HttpSimulado(json));
        var adapter = new LocalizacaoOpenMeteoAdapter(new ClienteOpenMeteo(http));

        await Assert.ThrowsAsync<FalhaIntegracaoException>(() => adapter.PesquisarAsync("Teste"));
    }

    [Fact]
    public async Task IndisponibilidadeHttpProduzFalhaExplicita()
    {
        using var manipulador = new HttpSimulado(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        using var http = new HttpClient(manipulador);
        var adapter = new LocalizacaoOpenMeteoAdapter(new ClienteOpenMeteo(http));

        await Assert.ThrowsAsync<FalhaIntegracaoException>(() => adapter.PesquisarAsync("São Paulo"));
    }

    [Fact]
    public async Task TimeoutProduzMensagemEspecifica()
    {
        using var http = new HttpClient(new HttpSimulado(_ => throw new TaskCanceledException()));
        var adapter = new LocalizacaoOpenMeteoAdapter(new ClienteOpenMeteo(http));

        FalhaIntegracaoException erro = await Assert.ThrowsAsync<FalhaIntegracaoException>(
            () => adapter.PesquisarAsync("São Paulo"));

        Assert.Contains("tempo limite", erro.Message);
    }
}
