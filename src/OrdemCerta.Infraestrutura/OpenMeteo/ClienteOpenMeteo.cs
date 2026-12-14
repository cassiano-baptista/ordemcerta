using System.Globalization;
using System.Text.Json;
using OrdemCerta.Aplicacao;

namespace OrdemCerta.Infraestrutura.OpenMeteo;

public sealed class ClienteOpenMeteo
{
    private const int DiasPrevisao = 16;
    private readonly HttpClient _httpClient;

    public ClienteOpenMeteo(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<RespostaGeocodificacao> PesquisarCidadesAsync(string cidade)
    {
        string endereco = "https://geocoding-api.open-meteo.com/v1/search"
            + $"?name={Uri.EscapeDataString(cidade)}&count=10&language=pt&countryCode=BR";
        return ObterAsync<RespostaGeocodificacao>(endereco);
    }

    public Task<RespostaPrevisao> ConsultarPrevisaoAsync(double latitude, double longitude)
    {
        string coordenadas = string.Create(CultureInfo.InvariantCulture,
            $"latitude={latitude}&longitude={longitude}");
        string endereco = $"https://api.open-meteo.com/v1/forecast?{coordenadas}"
            + $"&daily=precipitation_probability_max&timezone=auto&forecast_days={DiasPrevisao}";
        return ObterAsync<RespostaPrevisao>(endereco);
    }

    private async Task<T> ObterAsync<T>(string endereco)
    {
        try
        {
            using HttpResponseMessage resposta = await _httpClient.GetAsync(endereco);
            resposta.EnsureSuccessStatusCode();
            using Stream conteudo = await resposta.Content.ReadAsStreamAsync();
            T? dados = await JsonSerializer.DeserializeAsync<T>(conteudo);
            return dados ?? throw new FalhaIntegracaoException("A Open-Meteo retornou uma resposta vazia.");
        }
        catch (HttpRequestException erro)
        {
            throw new FalhaIntegracaoException("Não foi possível acessar a Open-Meteo (falha HTTP ou de rede).", erro);
        }
        catch (OperationCanceledException erro)
        {
            throw new FalhaIntegracaoException("O tempo limite de consulta à Open-Meteo foi excedido.", erro);
        }
        catch (JsonException erro)
        {
            throw new FalhaIntegracaoException("A Open-Meteo retornou JSON inválido ou incompatível.", erro);
        }
    }
}
