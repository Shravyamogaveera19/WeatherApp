namespace WeatherApp.Models;

public class Weather : WeatherBase
{
    public string City { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public double Temperature { get; set; }

    public string Description { get; set; } = string.Empty;

    public double FeelsLike { get; set; }

    public int Humidity { get; set; }

    public double WindSpeed { get; set; }

    public int Pressure { get; set; }

    public string IconUrl { get; set; } = string.Empty;

    private int _weatherCode;

    public int WeatherCode
    {
        get => _weatherCode;
        set => _weatherCode = value;
    }

    public override string GetDescription()
    {
        return Description;
    }

    public override string GetIcon()
    {
        return IconUrl;
    }

    public override string GetFormattedTime()
    {
        return $"Last updated: {base.GetFormattedTime()}";
    }

    public string GetWeatherSummary()
    {
        return $"{City}, {Country}: {Temperature}°C - {Description} (Feels like {FeelsLike}°C)";
    }
}
