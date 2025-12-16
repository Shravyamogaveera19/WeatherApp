# Weather Prediction App

A modern C# WPF desktop application for checking real-time weather information. The app features a clean, intuitive UI and uses the Open-Meteo free weather API to fetch accurate weather data.

## Features

- 🌤️ Real-time weather forecasts
- 📍 City-based weather search
- 🌡️ Temperature display in Fahrenheit
- 💧 Humidity, wind speed, and pressure information
- 🎨 Modern, responsive UI design
- ⚡ Async API calls for smooth user experience
- 🔍 Error handling and user feedback

## Requirements

- .NET 6.0 or later
- Windows (for WPF support)
- Internet connection (for weather API)

## Installation

1. Clone or download this repository
2. Open the project in Visual Studio or VS Code
3. Restore NuGet packages:
   ```
   dotnet restore
   ```

## Building

Build the project:

```
dotnet build
```

## Running

Run the application:

```
dotnet run
```

Or build and run in release mode:

```
dotnet run --configuration Release
```

## Usage

1. Launch the application
2. Enter a city name in the search box (e.g., "New York", "London", "Tokyo")
3. Click the "Search" button or press Enter
4. View the current weather conditions and detailed information

## Project Structure

```
WeatherApp/
├── Models/
│   └── Weather.cs          # Weather data model
├── Services/
│   └── WeatherService.cs   # API service for fetching weather
├── Views/
├── App.xaml                # Application configuration
├── App.xaml.cs             # Application code-behind
├── MainWindow.xaml         # Main UI definition
├── MainWindow.xaml.cs      # Main window logic
└── WeatherApp.csproj       # Project configuration
```

## API Information

This application uses the **Open-Meteo API**, a free and open-source weather API with no authentication required.

- **Weather API**: https://api.open-meteo.com/v1/forecast
- **Geocoding API**: https://geocoding-api.open-meteo.com/v1/search

## Dependencies

- **Newtonsoft.Json**: For JSON parsing and handling

## Features Explained

### Weather Display

- Shows current temperature in Fahrenheit
- Displays weather condition with emoji icon
- Shows "feels like" temperature

### Weather Details

- **Humidity**: Relative humidity percentage
- **Wind Speed**: Wind speed in mph
- **Pressure**: Atmospheric pressure in millibars
- **Feels Like**: Temperature adjusted for wind chill

### Error Handling

- Clear error messages for invalid cities
- Network error handling
- User-friendly notifications

## Future Enhancements

- 5-day forecast
- Temperature unit toggle (Fahrenheit/Celsius)
- Favorite cities management
- Weather alerts
- Dark theme support
- Hourly forecast

## License

This project is open-source and available for personal use.

## Troubleshooting

**"Could not find weather data for 'City'"**

- Check the spelling of the city name
- Try entering just the city name without the country
- Ensure you have an active internet connection

**Application won't start**

- Make sure you have .NET 6.0 or later installed
- Run `dotnet restore` to restore dependencies
- Check that all files are in the correct directories

**No network connectivity**

- Verify your internet connection
- Check if the Open-Meteo API is accessible
