using AeroSim.Core.Models;

namespace AeroSim.Core.Navigation;

public static class DistanceCalculator
{
    private const double EarthRadiusMeters = 6_371_000;

    public static double CalculateDistanceMeters(Position start, Position end)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(end);

        double startLatitudeRadians = DegreesToRadians(start.Latitude);
        double endLatitudeRadians = DegreesToRadians(end.Latitude);
        double latitudeDifferenceRadians = endLatitudeRadians - startLatitudeRadians;
        double longitudeDifferenceRadians = DegreesToRadians(end.Longitude - start.Longitude);

        double latitudeComponent = Math.Sin(latitudeDifferenceRadians / 2);
        double longitudeComponent = Math.Sin(longitudeDifferenceRadians / 2);

        double haversine = (latitudeComponent * latitudeComponent)
            + (Math.Cos(startLatitudeRadians)
                * Math.Cos(endLatitudeRadians)
                * longitudeComponent
                * longitudeComponent);

        double centralAngle = 2 * Math.Asin(Math.Sqrt(Math.Clamp(haversine, 0, 1)));
        return EarthRadiusMeters * centralAngle;
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }
}
