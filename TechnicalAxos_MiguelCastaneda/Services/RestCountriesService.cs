using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TechnicalAxos_MiguelCastaneda.Models;

namespace TechnicalAxos_MiguelCastaneda.Services
{
    public class RestCountriesService : ICountryService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };
        private readonly HttpClient _http;
        public RestCountriesService(HttpClient? httpClient = null)
        {
            // HttpClient 
            _http = httpClient ?? new HttpClient();
        }

        public async Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken ct = default)
        {
            var url = "https://restcountries.com/v3.1/all?fields=name,region,capital,population,flags";
            var raw = await _http.GetFromJsonAsync<List<RestCountryDto>>(url, JsonOptions, ct) ?? new List<RestCountryDto>();

            var result = raw
                .Select(r => new Country
                {
                    Name = r.Name?.Common ?? "(unknown)",
                    Region = r.Region ?? string.Empty,
                    Capital = (r.Capital != null && r.Capital.Length > 0) ? r.Capital[0] : null,
                    Population = r.Population,
                    FlagPng = r.Flags?.Png
                })
                .OrderBy(c => c.Name)
                .ToList();

            return result;
        }

    }
}
