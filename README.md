# Smart Outdoor Activity Planner

C# console app for my final project. It gets a 7-day forecast from the
Open-Meteo API and tells you which days are good for an outdoor activity
based on your own temperature, rain, and wind preferences.

Weather data provided by [Open-Meteo](https://open-meteo.com) (free, no API key).

## Files
- `Program.cs` - menu, user input, API call, arrays, counters, report/file writing
- `WeatherResponse.cs` - classes that match the JSON (`WeatherResponse`, `DailyData`)
- `DailyForecast.cs` - class for one day (properties, constructor, `Evaluate()` method)

## How to run
Open `SmartPlanner.csproj` in Visual Studio and press Start, or from a terminal:

```
dotnet run
```

Needs .NET 8 and an internet connection.

## Decision rules
- **Recommended**: the high is inside your temperature range AND rain chance AND wind are at or under your limits.
- **Not Recommended**: rain is 20+ points over your limit OR wind is 10+ mph over OR the high is 10+ degrees outside your range OR two or more things are off.
- **Acceptable**: only one thing is a little bit off.

When you choose to save, the report is written to `WeatherReport.txt` (it gets overwritten each time).
