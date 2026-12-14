namespace OrdemCerta.Dominio;

public sealed class ResultadoPrevisao
{
    public PrevisaoMeteorologica? Previsao { get; }

    public string Motivo { get; }

    private ResultadoPrevisao(PrevisaoMeteorologica? previsao, string motivo)
    {
        Previsao = previsao;
        Motivo = motivo;
    }

    public static ResultadoPrevisao Disponivel(PrevisaoMeteorologica previsao)
    {
        ArgumentNullException.ThrowIfNull(previsao);
        return new ResultadoPrevisao(previsao, "Previsão meteorológica disponível.");
    }

    public static ResultadoPrevisao Indisponivel(string motivo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(motivo);
        return new ResultadoPrevisao(null, motivo);
    }
}
