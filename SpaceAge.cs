public class SpaceAge
{
    private const double EarthYearInSeconds = 31557600;
    private int seconds;
    public SpaceAge(int seconds)
    {
        this.seconds = seconds;
    }

    public double OnEarth()
    {
        return seconds / (1.0*EarthYearInSeconds);
    }

    public double OnMercury()
    {
        return seconds / (0.2408467 * EarthYearInSeconds);
    }

    public double OnVenus()
    {
        return seconds / (0.61519726 * EarthYearInSeconds);
    }

    public double OnMars()
    {
        return seconds / (1.8808158 * EarthYearInSeconds);
    }

    public double OnJupiter()
    {
        return seconds / (11.862615 * EarthYearInSeconds);
    }

    public double OnSaturn()
    {
        return seconds / (29.447498 * EarthYearInSeconds);
    }

    public double OnUranus()
    {
        return seconds / (84.016846 * EarthYearInSeconds);
    }

    public double OnNeptune()
    {
        return seconds / (164.79132 * EarthYearInSeconds);
    }
}
