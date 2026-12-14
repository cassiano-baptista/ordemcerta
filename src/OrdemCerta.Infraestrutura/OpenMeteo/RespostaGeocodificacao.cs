using System.Text.Json.Serialization;

namespace OrdemCerta.Infraestrutura.OpenMeteo;

public sealed class RespostaGeocodificacao
{
    [JsonPropertyName("results")]
    public List<LocalidadeOpenMeteo?>? Resultados { get; init; }
}

public sealed class LocalidadeOpenMeteo
{
    [JsonPropertyName("name")]
    public string? Nome { get; init; }

    [JsonPropertyName("admin1")]
    public string? Estado { get; init; }

    [JsonPropertyName("country_code")]
    public string? CodigoPais { get; init; }

    [JsonPropertyName("latitude")]
    public double? Latitude { get; init; }

    [JsonPropertyName("longitude")]
    public double? Longitude { get; init; }
}
