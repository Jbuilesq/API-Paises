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
                try
                {
                    if (string.IsNullOrWhiteSpace(name))
                        continue;

                    string url = $"https://countryapi.io/api/name/{name}?apikey={apiKey}";
                    Console.WriteLine($" Consultando API para: {name}");

                    var response = await _httpClient.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"⚠ Error al consultar {name}: {response.StatusCode}");
                        continue;
                    }

                    string json = await response.Content.ReadAsStringAsync();

                    // Validar si la respuesta está vacía o no es JSON
                    if (string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{"))
                    {
                        Console.WriteLine($"️ Respuesta vacía o inválida para {name}");
                        continue;
                    }

                    var data = JsonSerializer.Deserialize<Dictionary<string, Country>>(json, options);

                    if (data != null && data.Values.Any())
                    {
                        Console.WriteLine($" Se obtuvieron {data.Values.Count} país(es) para {name}");
                        results.AddRange(data.Values);
                    }
                    else
                    {
                        Console.WriteLine($"ℹ No se encontraron datos para {name}");
                    }
                }
                catch (HttpRequestException httpEx)
                {
                    Console.WriteLine($" Error HTTP al consultar {name}: {httpEx.Message}");
                }
                catch (JsonException jsonEx)
                {
                    Console.WriteLine($" Error al deserializar JSON de {name}: {jsonEx.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" Error inesperado al procesar {name}: {ex.Message}");
                }
            }

            Console.WriteLine($"🔎 Total países obtenidos: {results.Count}");
            return results;
        }
    }
}
