namespace OrdemCerta.Dominio;

public sealed record PrevisaoMeteorologica
{
    public DateOnly Data { get; }

    public int ProbabilidadeChuva { get; }

    public PrevisaoMeteorologica(DateOnly data, int probabilidadeChuva)
    {
        if (data == DateOnly.MinValue)
        {
            throw new ArgumentException("Data de previsão inválida.", nameof(data));
        }

        if (probabilidadeChuva is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(probabilidadeChuva), "Informe um percentual de 0 a 100.");
        }

        Data = data;
        ProbabilidadeChuva = probabilidadeChuva;
    }
}
