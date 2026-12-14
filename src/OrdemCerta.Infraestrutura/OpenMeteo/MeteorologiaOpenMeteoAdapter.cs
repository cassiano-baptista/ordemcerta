using OrdemCerta.Aplicacao;
using OrdemCerta.Aplicacao.Contratos;
using OrdemCerta.Dominio;

namespace OrdemCerta.Infraestrutura.OpenMeteo;

public sealed class MeteorologiaOpenMeteoAdapter : IServicoMeteorologico
{
    private readonly ClienteOpenMeteo _cliente;

    public MeteorologiaOpenMeteoAdapter(ClienteOpenMeteo cliente)
    {
        _cliente = cliente;
    }

    public async Task<ResultadoPrevisao> ConsultarAsync(Localidade localidade, DateOnly data)
    {
        try
        {
            Coordenadas coordenadas = localidade.Coordenadas;
            RespostaPrevisao resposta = await _cliente.ConsultarPrevisaoAsync(
                coordenadas.Latitude, coordenadas.Longitude);
            return Converter(resposta, data);
        }
        catch (FalhaIntegracaoException erro)
        {
            return ResultadoPrevisao.Indisponivel(erro.Message);
        }
    }

    private static ResultadoPrevisao Converter(RespostaPrevisao resposta, DateOnly data)
    {
        PrevisaoDiariaOpenMeteo? diaria = resposta.Diaria;

        if (diaria?.Datas is null || diaria.ProbabilidadesMaximasChuva is null
            || diaria.Datas.Count == 0 || diaria.Datas.Count != diaria.ProbabilidadesMaximasChuva.Count)
        {
            return ResultadoPrevisao.Indisponivel("A Open-Meteo retornou dados diários ausentes ou inconsistentes.");
        }

        int indice = diaria.Datas.IndexOf(data);

        if (indice < 0)
        {
            return ResultadoPrevisao.Indisponivel(
                "Sem previsão para a data solicitada no horizonte retornado pela Open-Meteo.");
        }

        int? probabilidadeChuva = diaria.ProbabilidadesMaximasChuva[indice];

        if (probabilidadeChuva is null or < 0 or > 100)
        {
            return ResultadoPrevisao.Indisponivel("Probabilidade de precipitação ausente ou inválida na Open-Meteo.");
        }

        return ResultadoPrevisao.Disponivel(new PrevisaoMeteorologica(data, probabilidadeChuva.Value));
    }
}
