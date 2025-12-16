using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using WeatherApp.Services;

namespace WeatherApp;

public partial class MainWindow : Window
{
    private readonly IWeatherService _weatherService;
    private List<string> _favorites = new();
    private string? _currentCity = null;
    private DispatcherTimer? _refreshTimer;

    public MainWindow()
    {
        InitializeComponent();
        _weatherService = new WeatherService();
        LoadFavorites();
        InitializeAutoRefresh();
    }

    private void InitializeAutoRefresh()
    {
        _refreshTimer = new DispatcherTimer();
        _refreshTimer.Interval = TimeSpan.FromMinutes(5);
        _refreshTimer.Tick += async (s, e) => await AutoRefreshWeather();
    }

    private async Task AutoRefreshWeather()
    {
        if (!string.IsNullOrEmpty(_currentCity))
        {
            try
            {
                var weather = await _weatherService.GetWeatherByCityAsync(_currentCity);
                if (weather != null)
                {
                    DisplayWeather(weather);
                }
            }
            catch
            {
                // Silent refresh failure
            }
        }
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        SearchWeather();
    }

    private void CityInput_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.Return)
        {
            SearchWeather();
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        CityInput.Clear();
        WeatherPanel.Visibility = Visibility.Collapsed;
        ErrorBox.Visibility = Visibility.Collapsed;
        LoadingText.Visibility = Visibility.Visible;
        LoadingText.Text = "Enter a city name and click Search...";
        _currentCity = null;
        _refreshTimer?.Stop();
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "Weather App v1.0\n\n" +
            "Features:\n" +
            "✨ Real-time weather data\n" +
            "⭐ Save favorite cities\n" +
            "🌡️ Temperature in Celsius\n\n" +
            "Data from: Open-Meteo API (Free)",
            "Settings & About",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void AddFavoriteButton_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(_currentCity) && !_favorites.Contains(_currentCity))
        {
            _favorites.Add(_currentCity);
            SaveFavorites();
            UpdateFavoritesPanel();
            MessageBox.Show($"✅ {_currentCity} added to favorites!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void SearchWeather()
    {
        var city = CityInput.Text.Trim();

        if (string.IsNullOrEmpty(city))
        {
            ShowError("Please enter a city name.");
            return;
        }

        LoadingText.Text = $"Fetching weather for {city}...";
        LoadingText.Visibility = Visibility.Visible;
        WeatherPanel.Visibility = Visibility.Collapsed;
        ErrorBox.Visibility = Visibility.Collapsed;
        SearchButton.IsEnabled = false;

        try
        {
            var weather = await _weatherService.GetWeatherByCityAsync(city);

            if (weather == null)
            {
                ShowError($"Could not find weather data for '{city}'. Please check the spelling and try again.");
                return;
            }

            _currentCity = weather.City;
            DisplayWeather(weather);
            LoadingText.Visibility = Visibility.Collapsed;
            _refreshTimer?.Start();
        }
        catch (Exception ex)
        {
            ShowError($"An error occurred: {ex.Message}");
        }
        finally
        {
            SearchButton.IsEnabled = true;
        }
    }

    private void DisplayWeather(Models.Weather weather)
    {
        CityName.Text = $"🌏 {weather.City}, {weather.Country}";
        Temperature.Text = $"{weather.Temperature:F1}°C";
        WeatherDescription.Text = weather.Description;
        FeelsLike.Text = $"Feels like {weather.FeelsLike:F1}°C";
        WeatherIcon.Text = weather.IconUrl;
        HumidityValue.Text = $"{weather.Humidity}%";
        WindSpeedValue.Text = $"{weather.WindSpeed:F1} km/h";
        PressureValue.Text = $"{weather.Pressure} mb";
        FeelsLikeValue.Text = $"{weather.FeelsLike:F1}°C";
        UpdateTime.Text = $"Last updated: {weather.LastUpdated:g}";

        if (_favorites.Contains(weather.City))
        {
            AddFavoriteButton.Content = "✅ In Favorites";
            AddFavoriteButton.IsEnabled = false;
            AddFavoriteButton.Background = System.Windows.Media.Brushes.Gray;
        }
        else
        {
            AddFavoriteButton.Content = "⭐ Add to Favorites";
            AddFavoriteButton.IsEnabled = true;
            AddFavoriteButton.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 215, 0));
        }

        WeatherPanel.Visibility = Visibility.Visible;
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorBox.Visibility = Visibility.Visible;
        WeatherPanel.Visibility = Visibility.Collapsed;
        LoadingText.Visibility = Visibility.Collapsed;
    }

    private void LoadFavorites()
    {
        try
        {
            string favFile = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? "", "favorites.txt");
            if (System.IO.File.Exists(favFile))
            {
                _favorites = System.IO.File.ReadAllLines(favFile).ToList();
            }
        }
        catch { }
        UpdateFavoritesPanel();
    }

    private void SaveFavorites()
    {
        try
        {
            string favFile = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? "", "favorites.txt");
            System.IO.File.WriteAllLines(favFile, _favorites);
        }
        catch { }
    }

    private void UpdateFavoritesPanel()
    {
        FavoritesWrap.Children.Clear();

        if (_favorites.Count == 0)
        {
            FavoritesPanel.Visibility = Visibility.Collapsed;
            return;
        }

        FavoritesPanel.Visibility = Visibility.Visible;

        foreach (var fav in _favorites)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.Margin = new Thickness(5);

            var button = new Button
            {
                Content = $"⭐ {fav}",
                Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(30, 58, 138)),
                Foreground = System.Windows.Media.Brushes.White,
                Padding = new Thickness(12, 8, 12, 8),
                FontSize = 12,
                Cursor = System.Windows.Input.Cursors.Hand,
                Tag = fav,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };
            button.Click += (s, e) =>
            {
                CityInput.Text = (string)button.Tag;
                SearchWeather();
            };
            Grid.SetColumn(button, 0);
            grid.Children.Add(button);

            var removeButton = new Button
            {
                Content = "✕",
                Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(220, 53, 69)),
                Foreground = System.Windows.Media.Brushes.White,
                Padding = new Thickness(8, 8, 8, 8),
                FontSize = 12,
                Cursor = System.Windows.Input.Cursors.Hand,
                Tag = fav,
                Width = 36,
                Height = 36,
                Margin = new Thickness(5, 0, 0, 0)
            };
            removeButton.Click += (s, e) =>
            {
                var cityToRemove = (string)removeButton.Tag;
                _favorites.Remove(cityToRemove);
                SaveFavorites();
                UpdateFavoritesPanel();
                MessageBox.Show($"❌ {cityToRemove} removed from favorites!", "Removed", MessageBoxButton.OK, MessageBoxImage.Information);
            };
            Grid.SetColumn(removeButton, 1);
            grid.Children.Add(removeButton);

            FavoritesWrap.Children.Add(grid);
        }
    }
}

