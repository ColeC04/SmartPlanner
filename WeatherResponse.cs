namespace SmartPlanner
{
    // These classes match the JSON that Open-Meteo sends back.
    // The property names are the same as the JSON keys so that
    // JsonSerializer.Deserialize<WeatherResponse>(json) can fill them in.
    public class WeatherResponse
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
        public string timezone { get; set; }
        public DailyData daily { get; set; }
    }

    public class DailyData
    {
        public string[] time { get; set; }
        public double[] temperature_2m_max { get; set; }
        public double[] temperature_2m_min { get; set; }
        public int[] precipitation_probability_max { get; set; }
        public double[] wind_speed_10m_max { get; set; }
    }
}
