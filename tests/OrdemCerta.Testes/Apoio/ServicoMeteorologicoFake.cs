using OrdemCerta.Aplicacao.Contratos;
using OrdemCerta.Dominio;

namespace OrdemCerta.Testes.Apoio;

internal sealed class ServicoMeteorologicoFake : IServicoMeteorologico
{
    private readonly Func<Localidade, ResultadoPrevisao> _obterPrevisao;

    public List<(Localidade Localidade, DateOnly Data)> Consultas { get; } = [];

    public ServicoMeteorologicoFake(ResultadoPrevisao resultado)
    {
        _obterPrevisao = _ => resultado;
    }

    public ServicoMeteorologicoFake(IReadOnlyDictionary<Coordenadas, ResultadoPrevisao> previsoes)
    {
        _obterPrevisao = localidade => previsoes[localidade.Coordenadas];
    }

    public Task<ResultadoPrevisao> ConsultarAsync(Localidade localidade, DateOnly data)
    {
        Consultas.Add((localidade, data));
        return Task.FromResult(_obterPrevisao(localidade));
    }
}
