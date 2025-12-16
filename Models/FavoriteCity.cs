namespace WeatherApp.Models;

public class FavoriteCity
{
    public int Id { get; set; }

    public string CityName { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public DateTime DateAdded { get; set; } = DateTime.Now;

    public int SearchCount { get; set; } = 0;
}
