using System.Net.Http;
using Newtonsoft.Json.Linq;
using WeatherApp.Models;

namespace WeatherApp.Services;

public class WeatherService : IWeatherService
{
    private const string ApiUrl = "https://api.open-meteo.com/v1/forecast";
    private const string GeoUrl = "https://geocoding-api.open-meteo.com/v1/search";
    private readonly HttpClient _httpClient;

    public WeatherService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<Weather?> GetWeatherByCityAsync(string city)
    {
        try
        {
            var coordinates = await GetCoordinatesAsync(city);
            if (coordinates == null)
                return null;

            var url = $"{ApiUrl}?latitude={coordinates.Latitude}&longitude={coordinates.Longitude}&current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m,pressure_msl&temperature_unit=celsius&wind_speed_unit=kmh";
            
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var jObject = JObject.Parse(content);
            var current = jObject["current"];

            if (current == null)
                return null;

            int weatherCode = (int)(current["weather_code"] ?? 0);

            var weather = new Weather
            {
                City = coordinates.Name,
                Country = coordinates.Country,
                Temperature = (double)(current["temperature_2m"] ?? 0),
                FeelsLike = (double)(current["temperature_2m"] ?? 0) - 5,
                Humidity = (int)(current["relative_humidity_2m"] ?? 0),
                WindSpeed = (double)(current["wind_speed_10m"] ?? 0),
                Pressure = (int)(current["pressure_msl"] ?? 0),
                WeatherCode = weatherCode,
                Description = GetWeatherDescription(weatherCode),
                LastUpdated = DateTime.Now,
                IconUrl = GetWeatherIcon(weatherCode)
            };

            return weather;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            return null;
        }
    }

    private async Task<GeoLocation?> GetCoordinatesAsync(string city)
    {
        try
        {
            var url = $"{GeoUrl}?name={Uri.EscapeDataString(city)}&count=1&language=en&format=json";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var jObject = JObject.Parse(content);
            var results = jObject["results"];

            if (results?.HasValues != true)
                return null;

            var result = results[0];
            return new GeoLocation
            {
                Name = (string)(result["name"] ?? ""),
                Country = (string)(result["country"] ?? ""),
                Latitude = (double)(result["latitude"] ?? 0),
                Longitude = (double)(result["longitude"] ?? 0)
            };
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Geocoding Error: {ex.Message}");
            return null;
        }
    }

    private string GetWeatherDescription(int code)
    {
        return code switch
        {
            0 => "Clear Sky",
            1 or 2 => "Mostly Clear",
            3 => "Overcast",
            45 or 48 => "Foggy",
            51 or 53 or 55 => "Drizzle",
            61 or 63 or 65 => "Rain",
            71 or 73 or 75 => "Snow",
            77 => "Snow Grains",
            80 or 81 or 82 => "Rain Showers",
            85 or 86 => "Snow Showers",
            95 or 96 or 99 => "Thunderstorm",
            _ => "Unknown"
        };
    }

    private string GetWeatherIcon(int code)
    {
        return code switch
        {
            0 => "☀️",
            1 or 2 => "🌤️",
            3 => "☁️",
            45 or 48 => "🌫️",
            51 or 53 or 55 => "🌦️",
            61 or 63 or 65 => "🌧️",
            71 or 73 or 75 => "❄️",
            77 => "❄️",
            80 or 81 or 82 => "⛈️",
            85 or 86 => "❄️",
            95 or 96 or 99 => "⛈️",
            _ => "🌡️"
        };
    }
}

public class GeoLocation
{
    public string Name { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }
}
