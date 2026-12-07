namespace SmartPlanner
{
    // One object of this class = one day of the forecast.
    // The program stores 7 of these in an array (DailyForecast[]).
    public class DailyForecast
    {
        // Properties
        public string Date { get; set; }
        public double HighTemp { get; set; }
        public double LowTemp { get; set; }
        public int RainChance { get; set; }
        public double WindSpeed { get; set; }
        public string Result { get; set; }
        public string Reason { get; set; }

        // Constructor
        public DailyForecast(string date, double highTemp, double lowTemp, int rainChance, double windSpeed)
        {
            Date = date;
            HighTemp = highTemp;
            LowTemp = lowTemp;
            RainChance = rainChance;
            WindSpeed = windSpeed;
            Result = "Not evaluated";
            Reason = "";
        }

        // Turns "2026-12-01" into "Dec 1" so it is easier to read
        public string ShortDate()
        {
            DateTime d = DateTime.Parse(Date);
            return d.ToString("MMM d");
        }

        // Compares this day to the user's preferences and sets Result and Reason.
        //
        // My decision rules:
        //   - The daytime high has to be inside the user's temperature range.
        //   - Rain chance and wind have to be at or below the user's limits.
        //   Recommended     = everything is within the preferences
        //   Not Recommended = something is WAY off (rain 20+ points over, wind 10+ mph over,
        //                     high 10+ degrees outside the range) OR two or more things are off
        //   Acceptable      = only one thing is a little bit off
        public void Evaluate(double minTemp, double maxTemp, int maxRain, double maxWind)
        {
            bool tempOk = HighTemp >= minTemp && HighTemp <= maxTemp;
            bool rainOk = RainChance <= maxRain;
            bool windOk = WindSpeed <= maxWind;

            // count how many conditions are outside the preferences
            int problems = 0;
            string reasons = "";

            if (!tempOk)
            {
                problems++;
                if (HighTemp < minTemp)
                {
                    reasons += "high of " + HighTemp.ToString("0.#") + "F is below your minimum of " + minTemp + "F; ";
                }
                else
                {
                    reasons += "high of " + HighTemp.ToString("0.#") + "F is above your maximum of " + maxTemp + "F; ";
                }
            }
            if (!rainOk)
            {
                problems++;
                reasons += "rain chance of " + RainChance + "% is over your limit of " + maxRain + "%; ";
            }
            if (!windOk)
            {
                problems++;
                reasons += "wind of " + WindSpeed.ToString("0.0") + " mph is over your limit of " + maxWind + " mph; ";
            }

            // "way off" checks
            bool wayTooRainy = RainChance > maxRain + 20;
            bool wayTooWindy = WindSpeed > maxWind + 10;
            bool wayOffTemp = HighTemp < minTemp - 10 || HighTemp > maxTemp + 10;

            if (tempOk && rainOk && windOk)
            {
                Result = "Recommended";
                Reason = "temperature, rain chance, and wind are all within your preferences.";
            }
            else if (wayTooRainy || wayTooWindy || wayOffTemp || problems >= 2)
            {
                Result = "Not Recommended";
                Reason = reasons.TrimEnd(' ', ';') + ".";
            }
            else
            {
                Result = "Acceptable";
                Reason = "only slightly outside your preferences: " + reasons.TrimEnd(' ', ';') + ".";
            }
        }
    }
}
