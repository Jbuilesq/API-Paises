using System.Net.Http;
using System.Text.Json;
using API_Paises2.Models;

namespace API_Paises2.Services
{
    public class CountryApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string apiKey = "W0GWbWyba3etm5Ik8LBlnSxisbCXUtBjG6lOaKFv";

        public CountryApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Country>> GetCountriesAsync(string[] countryNames)
        {
            var results = new List<Country>();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            foreach (var name in countryNames)
            {
                string url = $"https://countryapi.io/api/name/{name}?apikey={apiKey}";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    continue;

                string json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<Dictionary<string, Country>>(json, options);

                if (data != null && data.Values.Any())
                    results.AddRange(data.Values);
            }

            return results;
        }

    }
}