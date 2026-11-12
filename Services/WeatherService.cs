
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace TaskFlowPro.Services
{
    public class WeatherService
    {
        private readonly HttpClient httpClient;

        public WeatherService(HttpClient client)
        {
            httpClient = client;
            httpClient.Timeout = TimeSpan.FromSeconds(12);
        }

        // Default campus location:
        // Purdue University Northwest, Hammond campus.
        // Change these coordinates if needed.
        private const double Latitude = 41.584;
        private const double Longitude = -87.473;

        public async Task<WeatherInfo> GetWeatherAsync(
            CancellationToken cancellationToken = default)
        {
            string url =
                "https://api.open-meteo.com/v1/forecast" +
                $"?latitude={Latitude}" +
                $"&longitude={Longitude}" +
                "&current=temperature_2m,apparent_temperature," +
                "relative_humidity_2m,weather_code,is_day," +
                "wind_speed_10m" +
                "&temperature_unit=fahrenheit" +
                "&wind_speed_unit=mph" +
                "&timezone=auto";

            using var response = await httpClient.GetAsync(
                url, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result =
                await response.Content.ReadFromJsonAsync<
                    WeatherApiResponse>(
                    cancellationToken: cancellationToken);

            if (result?.Current == null)
            {
                throw new Exception(
                    "Weather data was not available.");
            }

            var current = result.Current;

            return new WeatherInfo
            {
                Location = "Hammond, Indiana",
                Temperature = current.Temperature,
                FeelsLike = current.FeelsLike,
                Humidity = current.Humidity,
                WindSpeed = current.WindSpeed,
                WeatherCode = current.WeatherCode,
                IsDay = current.IsDay == 1,
                Condition = GetCondition(
                    current.WeatherCode),
                StudyAdvice = GetStudyAdvice(
                    current.WeatherCode,
                    current.Temperature)
            };
        }

        private static string GetCondition(int code)
        {
            return code switch
            {
                0 => "Clear sky",
                1 => "Mainly clear",
                2 => "Partly cloudy",
                3 => "Overcast",
                45 or 48 => "Foggy",
                51 or 53 or 55 => "Drizzle",
                56 or 57 => "Freezing drizzle",
                61 or 63 or 65 => "Rainy",
                66 or 67 => "Freezing rain",
                71 or 73 or 75 or 77 => "Snowy",
                80 or 81 or 82 => "Rain showers",
                85 or 86 => "Snow showers",
                95 or 96 or 99 => "Thunderstorms",
                _ => "Conditions unavailable"
            };
        }

        private static string GetStudyAdvice(
            int code, double temperature)
        {
            if (code >= 95)
                return "Thunderstorms nearby. Study indoors.";

            if (code >= 51 && code <= 86)
                return "Wet weather. A cozy indoor study session is ideal.";

            if (temperature < 40)
                return "It's chilly outside. Stay warm while studying.";

            if (temperature > 90)
                return "It's hot outside. Stay hydrated and study somewhere cool.";

            if (code <= 2)
                return "Nice weather for a short outdoor study break.";

            return "A good day to stay focused on your assignments.";
        }

        private sealed class WeatherApiResponse
        {
            [JsonPropertyName("current")]
            public CurrentWeather? Current { get; set; }
        }

        private sealed class CurrentWeather
        {
            [JsonPropertyName("temperature_2m")]
            public double Temperature { get; set; }

            [JsonPropertyName("apparent_temperature")]
            public double FeelsLike { get; set; }

            [JsonPropertyName("relative_humidity_2m")]
            public int Humidity { get; set; }

            [JsonPropertyName("wind_speed_10m")]
            public double WindSpeed { get; set; }

            [JsonPropertyName("weather_code")]
            public int WeatherCode { get; set; }

            [JsonPropertyName("is_day")]
            public int IsDay { get; set; }
        }
    }

    public class WeatherInfo
    {
        public string Location { get; set; } = "";
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public int WeatherCode { get; set; }
        public bool IsDay { get; set; }
        public string Condition { get; set; } = "";
        public string StudyAdvice { get; set; } = "";
    }
}
