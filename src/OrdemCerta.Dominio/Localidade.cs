namespace OrdemCerta.Dominio;

public sealed record Localidade
{
    public string Nome { get; }

    public Coordenadas Coordenadas { get; }

    public Localidade(string nome, Coordenadas coordenadas)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        ArgumentNullException.ThrowIfNull(coordenadas);
        Nome = nome.Trim();
        Coordenadas = coordenadas;
    }
}
