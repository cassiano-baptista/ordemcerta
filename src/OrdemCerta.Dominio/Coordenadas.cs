namespace OrdemCerta.Dominio;

public sealed record Coordenadas
{
    public double Latitude { get; }

    public double Longitude { get; }

    public Coordenadas(double latitude, double longitude)
    {
        if (!double.IsFinite(latitude) || latitude is < -90 or > 90)
        {
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude inválida.");
        }

        if (!double.IsFinite(longitude) || longitude is < -180 or > 180)
        {
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude inválida.");
        }

        Latitude = latitude;
        Longitude = longitude;
    }
}
