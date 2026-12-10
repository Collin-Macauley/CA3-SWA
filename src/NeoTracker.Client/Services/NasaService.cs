using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using NeoTracker.Client.Models;

namespace NeoTracker.Client.Services
{
    // calls NASA's NeoWs API
    public class NasaService
    {
        private readonly HttpClient http;
        private readonly string apiKey;

        // NASA sends numbers as strings
        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        public NasaService(HttpClient http, string apiKey)
        {
            this.http = http;
            this.apiKey = apiKey;
        }

        // asteroids between two dates
        public Task<NeoFeed> GetFeedAsync(DateOnly start, DateOnly end)
        {
            return GetAsync<NeoFeed>($"neo/rest/v1/feed?start_date={start:yyyy-MM-dd}&end_date={end:yyyy-MM-dd}");
        }

        // shared helper for all NASA calls
        private async Task<T> GetAsync<T>(string url)
        {
            char separator = url.Contains('?') ? '&' : '?';
            HttpResponseMessage response;

            try
            {
                response = await http.GetAsync($"{url}{separator}api_key={apiKey}");
            }
            catch (HttpRequestException)
            {
                throw new NasaApiException("Couldn't reach NASA's API. Check your internet connection.");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new NasaApiException(MessageFor(response.StatusCode));
            }

            try
            {
                return await response.Content.ReadFromJsonAsync<T>(jsonOptions)
                    ?? throw new NasaApiException("NASA's API returned no data.");
            }
            catch (JsonException)
            {
                throw new NasaApiException("NASA's API returned data in an unexpected format.");
            }
        }

        private static string MessageFor(HttpStatusCode status)
        {
            return status switch
            {
                HttpStatusCode.BadRequest => "NASA couldn't process that request. Check your dates.",
                HttpStatusCode.Forbidden => "The NASA API key is missing or invalid.",
                HttpStatusCode.NotFound => "No asteroid was found with that ID.",
                HttpStatusCode.TooManyRequests => "Too many requests to NASA. Please wait a while and try again.",
                _ => $"NASA's API returned an error ({(int)status}). Please try again later."
            };
        }
    }

    // error message for the user
    public class NasaApiException : Exception
    {
        public NasaApiException(string message) : base(message)
        {
        }
    }
}
