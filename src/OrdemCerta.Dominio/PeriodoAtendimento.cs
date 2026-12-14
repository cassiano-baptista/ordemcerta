namespace OrdemCerta.Dominio;

public sealed record PeriodoAtendimento
{
    public DateOnly DataProgramada { get; }

    public DateOnly Prazo { get; }

    public PeriodoAtendimento(DateOnly dataProgramada, DateOnly prazo)
    {
        if (dataProgramada == DateOnly.MinValue || prazo < dataProgramada)
        {
            throw new ArgumentException("O prazo deve ser igual ou posterior a uma data programada válida.");
        }

        DataProgramada = dataProgramada;
        Prazo = prazo;
    }
}
