using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TechnicalAxos_MiguelCastaneda.Models
{
    public class Country
    {
        public string Name { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string? Capital { get; set; }
        public long? Population { get; set; }
        public string? FlagPng { get; set; }
    }
    public class RestCountryDto
    {
        [JsonPropertyName("name")] public CountryNameDto? Name { get; set; }
        [JsonPropertyName("region")] public string? Region { get; set; }
        [JsonPropertyName("capital")] public string[]? Capital { get; set; }
        [JsonPropertyName("population")]
        public long? Population
        {
            get;
            set;
        }
        [JsonPropertyName("flags")] public FlagsDto? Flags { get; set; }
    }

    public class CountryNameDto
    {
        [JsonPropertyName("common")] public string? Common { get; set; }
    }
    public class FlagsDto
    {
        [JsonPropertyName("png")] public string? Png { get; set; }
    }
}
