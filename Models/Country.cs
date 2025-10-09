using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace API_Paises2.Models
{
    public class Country
    {
        [Key]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("capital")]
        public string? Capital { get; set; }

        [JsonPropertyName("population")]
        public long Population { get; set; }

        // Ignorada por EF, solo se usa para deserializar el JSON original
        [NotMapped]
        [JsonPropertyName("languages")]
        public Dictionary<string, string>? LanguagesJson
        {
            get => Languages?.ToDictionary(l => l, l => l);
            set => Languages = value?.Values.ToList();
        }

        [JsonIgnore]
        public List<string>? Languages { get; set; }

        
        [NotMapped]
        [JsonPropertyName("flag")]
        public FlagInfo? FlagInfo { get; set; }

        [JsonIgnore]
        public string? Flag { get; set; }
    }

   
    [NotMapped] 
    public class FlagInfo
    {
        [JsonPropertyName("small")]
        public string? Small { get; set; }

        [JsonPropertyName("medium")]
        public string? Medium { get; set; }

        [JsonPropertyName("large")]
        public string? Large { get; set; }
    }
}