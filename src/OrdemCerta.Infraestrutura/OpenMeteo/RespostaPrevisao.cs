using System.Text.Json.Serialization;

namespace OrdemCerta.Infraestrutura.OpenMeteo;

public sealed class RespostaPrevisao
{
    [JsonPropertyName("daily")]
    public PrevisaoDiariaOpenMeteo? Diaria { get; init; }
}

public sealed class PrevisaoDiariaOpenMeteo
{
    [JsonPropertyName("time")]
    public List<DateOnly>? Datas { get; init; }

    [JsonPropertyName("precipitation_probability_max")]
    public List<int?>? ProbabilidadesMaximasChuva { get; init; }
}
