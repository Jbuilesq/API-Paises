using System.Net.Http;
using System.Text.Json;
using API_Paises2.Models;

namespace API_Paises2.Services
{
    public class CountryApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string apiKey = "oMW7LL4qekKPvMR8Ce6L9Pk2UIQyNhp32PbB7eaB";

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
                Console.WriteLine(response);
                if (!response.IsSuccessStatusCode)
                    Console.WriteLine("hay un problema con la APIIII");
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