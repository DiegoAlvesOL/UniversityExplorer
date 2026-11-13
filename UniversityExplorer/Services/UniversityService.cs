using UniversityExplorer.Models;

namespace UniversityExplorer.Services;

public class UniversityService
{
    private readonly HttpClient _httpClient;

    public UniversityService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<University>> GetUniversitiesByCountryAsync(string countryName)
    {
        var encodedCountryName = Uri.EscapeDataString(countryName);

        var universities = await _httpClient.GetFromJsonAsync<List<University>>($"search?country={encodedCountryName}");

        return universities ?? new List<University>();
    } 
}