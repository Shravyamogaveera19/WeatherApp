using WeatherApp.Data;
using WeatherApp.Models;

namespace WeatherApp.Services;

public interface IFavoritesRepository
{
    Task<List<FavoriteCity>> GetAllFavoritesAsync();

    Task<bool> AddFavoriteAsync(FavoriteCity city);

    Task<bool> RemoveFavoriteAsync(string cityName);

    Task<bool> IsFavoriteAsync(string cityName);

    Task UpdateSearchCountAsync(string cityName);
}

public class FavoritesRepository : IFavoritesRepository
{
    private readonly WeatherAppDbContext _context;

    public FavoritesRepository()
    {
        _context = new WeatherAppDbContext();
    }

    public async Task<List<FavoriteCity>> GetAllFavoritesAsync()
    {
        try
        {
            return await Task.FromResult(_context.FavoriteCities.OrderBy(f => f.CityName).ToList());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error retrieving favorites: {ex.Message}");
            return new List<FavoriteCity>();
        }
    }

    public async Task<bool> AddFavoriteAsync(FavoriteCity city)
    {
        try
        {
            if (_context.FavoriteCities.Any(f => f.CityName == city.CityName))
                return false;

            _context.FavoriteCities.Add(city);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error adding favorite: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> RemoveFavoriteAsync(string cityName)
    {
        try
        {
            var city = _context.FavoriteCities.FirstOrDefault(f => f.CityName == cityName);
            if (city == null)
                return false;

            _context.FavoriteCities.Remove(city);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error removing favorite: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> IsFavoriteAsync(string cityName)
    {
        try
        {
            return await Task.FromResult(_context.FavoriteCities.Any(f => f.CityName == cityName));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error checking favorite: {ex.Message}");
            return false;
        }
    }

    public async Task UpdateSearchCountAsync(string cityName)
    {
        try
        {
            var city = _context.FavoriteCities.FirstOrDefault(f => f.CityName == cityName);
            if (city != null)
            {
                city.SearchCount++;
                _context.FavoriteCities.Update(city);
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error updating search count: {ex.Message}");
        }
    }
}

public interface IWeatherHistoryRepository
{
    Task<bool> AddWeatherHistoryAsync(WeatherHistory history);

    Task<List<WeatherHistory>> GetCityHistoryAsync(string cityName, int limit = 10);

    Task<List<WeatherHistory>> GetAllHistoryAsync(int limit = 100);
}

public class WeatherHistoryRepository : IWeatherHistoryRepository
{
    private readonly WeatherAppDbContext _context;

    public WeatherHistoryRepository()
    {
        _context = new WeatherAppDbContext();
    }

    public async Task<bool> AddWeatherHistoryAsync(WeatherHistory history)
    {
        try
        {
            _context.WeatherHistories.Add(history);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error adding weather history: {ex.Message}");
            return false;
        }
    }

    public async Task<List<WeatherHistory>> GetCityHistoryAsync(string cityName, int limit = 10)
    {
        try
        {
            return await Task.FromResult(
                _context.WeatherHistories
                    .Where(h => h.CityName == cityName)
                    .OrderByDescending(h => h.RecordedTime)
                    .Take(limit)
                    .ToList()
            );
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error retrieving history: {ex.Message}");
            return new List<WeatherHistory>();
        }
    }

    public async Task<List<WeatherHistory>> GetAllHistoryAsync(int limit = 100)
    {
        try
        {
            return await Task.FromResult(
                _context.WeatherHistories
                    .OrderByDescending(h => h.RecordedTime)
                    .Take(limit)
                    .ToList()
            );
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error retrieving all history: {ex.Message}");
            return new List<WeatherHistory>();
        }
    }
}
