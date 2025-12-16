namespace WeatherApp.Models;

public abstract class WeatherBase
{
    public DateTime LastUpdated { get; set; }

    public abstract string GetDescription();

    public abstract string GetIcon();

    public virtual string GetFormattedTime()
    {
        return LastUpdated.ToString("g");
    }
}
