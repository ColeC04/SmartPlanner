using System.Text.Json;

namespace SmartPlanner
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Predefined locations stored in parallel arrays
            string[] locationNames = { "Norman, Oklahoma", "Dallas, Texas", "Denver, Colorado", "Chicago, Illinois" };
            double[] latitudes = { 35.22, 32.78, 39.74, 41.88 };
            double[] longitudes = { -97.44, -96.80, -104.99, -87.63 };
            string[] timezones = { "America%2FChicago", "America%2FChicago", "America%2FDenver", "America%2FChicago" };

            HttpClient client = new HttpClient();
            string again = "Y";

            Console.WriteLine("=========================================");
            Console.WriteLine("     SMART OUTDOOR ACTIVITY PLANNER");
            Console.WriteLine("=========================================");

            while (again == "Y")
            {
                // ---------- 1. Select a location ----------
                int choice = 0;
                while (choice < 1 || choice > locationNames.Length)
                {
                    Console.WriteLine();
                    Console.WriteLine("Select a location:");
                    for (int i = 0; i < locationNames.Length; i++)
                    {
                        Console.WriteLine((i + 1) + ". " + locationNames[i]);
                    }
                    Console.Write("Enter your choice: ");
                    choice = Convert.ToInt32(Console.ReadLine());

                    if (choice < 1 || choice > locationNames.Length)
                    {
                        Console.WriteLine("Invalid choice. Please enter a number from 1 to " + locationNames.Length + ".");
                    }
                }
                int index = choice - 1;
                string location = locationNames[index];

                // ---------- 2. Activity ----------
                Console.Write("Enter your outdoor activity: ");
                string activity = Console.ReadLine();
                while (activity == null || activity.Trim() == "")
                {
                    Console.Write("Activity cannot be blank. Enter your outdoor activity: ");
                    activity = Console.ReadLine();
                }
                activity = activity.Trim();

                // ---------- 3. Temperature range ----------
                double minTemp = 0;
                double maxTemp = 0;
                bool tempsValid = false;
                while (!tempsValid)
                {
                    Console.Write("Preferred minimum temperature (F): ");
                    minTemp = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Preferred maximum temperature (F): ");
                    maxTemp = Convert.ToDouble(Console.ReadLine());

                    if (minTemp >= maxTemp)
                    {
                        Console.WriteLine("The minimum temperature must be lower than the maximum. Please try again.");
                    }
                    else if (minTemp < -50 || maxTemp > 130)
                    {
                        Console.WriteLine("Please enter temperatures between -50F and 130F.");
                    }
                    else
                    {
                        tempsValid = true;
                    }
                }

                // ---------- 4. Rain and wind limits ----------
                int maxRain = -1;
                while (maxRain < 0 || maxRain > 100)
                {
                    Console.Write("Maximum precipitation probability (%): ");
                    maxRain = Convert.ToInt32(Console.ReadLine());
                    if (maxRain < 0 || maxRain > 100)
                    {
                        Console.WriteLine("Precipitation probability must be between 0 and 100. Please try again.");
                    }
                }

                double maxWind = -1;
                while (maxWind < 0 || maxWind > 150)
                {
                    Console.Write("Maximum wind speed (mph): ");
                    maxWind = Convert.ToDouble(Console.ReadLine());
                    if (maxWind < 0 || maxWind > 150)
                    {
                        Console.WriteLine("Wind speed must be between 0 and 150 mph. Please try again.");
                    }
                }

                // ---------- 5. Get the forecast from Open-Meteo ----------
                Console.WriteLine();
                Console.WriteLine("Retrieving weather forecast...");

                string url = "https://api.open-meteo.com/v1/forecast?latitude=" + latitudes[index]
                    + "&longitude=" + longitudes[index]
                    + "&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max"
                    + "&temperature_unit=fahrenheit&wind_speed_unit=mph"
                    + "&timezone=" + timezones[index]
                    + "&forecast_days=7";

                WeatherResponse report = null;
                try
                {
                    string json = await client.GetStringAsync(url);
                    report = JsonSerializer.Deserialize<WeatherResponse>(json);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Could not get the forecast: " + ex.Message);
                }

                // make sure we actually got data back before using it
                if (report == null || report.daily == null || report.daily.time == null || report.daily.time.Length == 0)
                {
                    Console.WriteLine("No forecast data was received. Check your internet connection and try again.");
                }
                else
                {
                    // ---------- 6. Put the JSON data into arrays ----------
                    string[] dates = report.daily.time;
                    double[] highs = report.daily.temperature_2m_max;
                    double[] lows = report.daily.temperature_2m_min;
                    int[] rainChances = report.daily.precipitation_probability_max;
                    double[] winds = report.daily.wind_speed_10m_max;

                    // ---------- 7. Array of objects + evaluate each day ----------
                    Console.WriteLine("Evaluating your preferences...");
                    DailyForecast[] forecasts = new DailyForecast[dates.Length];

                    int recommendedCount = 0;
                    int acceptableCount = 0;
                    int notRecommendedCount = 0;

                    for (int i = 0; i < dates.Length; i++)
                    {
                        forecasts[i] = new DailyForecast(dates[i], highs[i], lows[i], rainChances[i], winds[i]);
                        forecasts[i].Evaluate(minTemp, maxTemp, maxRain, maxWind);

                        if (forecasts[i].Result == "Recommended")
                        {
                            recommendedCount++;
                        }
                        else if (forecasts[i].Result == "Acceptable")
                        {
                            acceptableCount++;
                        }
                        else
                        {
                            notRecommendedCount++;
                        }
                    }

                    // ---------- 8. Build the report text ----------
                    // The same text is shown on screen and saved to the file.
                    string reportText = BuildReport(location, activity, minTemp, maxTemp, maxRain, maxWind,
                        forecasts, recommendedCount, acceptableCount, notRecommendedCount);

                    Console.WriteLine();
                    Console.WriteLine(reportText);

                    // ---------- 9. Save to a file ----------
                    string save = AskYesNo("Would you like to save this report? (Y/N): ");
                    if (save == "Y")
                    {
                        string fileName = "WeatherReport.txt";
                        File.WriteAllText(fileName, reportText);
                        Console.WriteLine("Report saved to " + fileName + ".");
                        Console.WriteLine("Full path: " + Path.GetFullPath(fileName));
                    }
                }

                // ---------- 10. Again? ----------
                Console.WriteLine();
                again = AskYesNo("Would you like to evaluate another activity? (Y/N): ");
            }

            Console.WriteLine();
            Console.WriteLine("Thank you for using the Smart Outdoor Activity Planner.");
            Console.WriteLine("Weather data provider: Open-Meteo (https://open-meteo.com)");
        }

        // Keeps asking until the user types Y or N (upper or lower case)
        static string AskYesNo(string question)
        {
            Console.Write(question);
            string answer = Console.ReadLine().Trim().ToUpper();
            while (answer != "Y" && answer != "N")
            {
                Console.Write("Please enter Y or N: ");
                answer = Console.ReadLine().Trim().ToUpper();
            }
            return answer;
        }

        // Puts the whole report together as one string
        static string BuildReport(string location, string activity, double minTemp, double maxTemp,
            int maxRain, double maxWind, DailyForecast[] forecasts,
            int recommendedCount, int acceptableCount, int notRecommendedCount)
        {
            string line = "--------------------------------------------------------------";
            string text = "";

            text += "SMART OUTDOOR ACTIVITY PLANNER - RECOMMENDATION REPORT\n";
            text += line + "\n";
            text += "Report created: " + DateTime.Now.ToString("MMMM d, yyyy h:mm tt") + "\n";
            text += "Location:       " + location + "\n";
            text += "Activity:       " + activity + "\n";
            text += "\n";
            text += "Your Preferences\n";
            text += "  Temperature range:         " + minTemp + "F to " + maxTemp + "F\n";
            text += "  Max precipitation chance:  " + maxRain + "%\n";
            text += "  Max wind speed:            " + maxWind + " mph\n";
            text += "\n";
            text += "7-Day Forecast and Recommendations\n";
            text += line + "\n";
            text += "Date".PadRight(10) + "High / Low (F)".PadRight(17) + "Rain (%)".PadRight(11)
                  + "Wind (mph)".PadRight(13) + "Result\n";
            text += line + "\n";

            for (int i = 0; i < forecasts.Length; i++)
            {
                string temps = forecasts[i].HighTemp.ToString("0") + " / " + forecasts[i].LowTemp.ToString("0");
                text += forecasts[i].ShortDate().PadRight(10)
                      + temps.PadRight(17)
                      + forecasts[i].RainChance.ToString().PadRight(11)
                      + forecasts[i].WindSpeed.ToString("0.0").PadRight(13)
                      + forecasts[i].Result + "\n";
            }
            text += line + "\n";
            text += "\n";
            text += "Recommendation Summary\n";
            text += "  Recommended:     " + recommendedCount + " days\n";
            text += "  Acceptable:      " + acceptableCount + " days\n";
            text += "  Not Recommended: " + notRecommendedCount + " days\n";
            text += "\n";
            text += "Reasons for Each Day\n";
            for (int i = 0; i < forecasts.Length; i++)
            {
                text += "  " + forecasts[i].ShortDate() + ": " + forecasts[i].Result + " - " + forecasts[i].Reason + "\n";
            }
            text += "\n";
            text += "Weather data provided by Open-Meteo (https://open-meteo.com)\n";
            return text;
        }
    }
}
