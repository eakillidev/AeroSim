namespace AeroSim.Core.Models;

public sealed class Position
{
    public Position(double latitude, double longitude, double altitudeMeters)
    {
        if (!double.IsFinite(latitude) || latitude is < -90 or > 90)
        {
            throw new ArgumentOutOfRangeException(
                nameof(latitude),
                latitude,
                "Latitude must be a finite value between -90 and 90 degrees.");
        }

        if (!double.IsFinite(longitude) || longitude is < -180 or > 180)
        {
            throw new ArgumentOutOfRangeException(
                nameof(longitude),
                longitude,
                "Longitude must be a finite value between -180 and 180 degrees.");
        }

        if (!double.IsFinite(altitudeMeters) || altitudeMeters < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(altitudeMeters),
                altitudeMeters,
                "Altitude must be a finite, non-negative value.");
        }

        Latitude = latitude;
        Longitude = longitude;
        AltitudeMeters = altitudeMeters;
    }

    public double Latitude { get; }

    public double Longitude { get; }

    public double AltitudeMeters { get; }
}
