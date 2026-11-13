using UniversityExplorer.Models;

namespace UniversityExplorer.Services;

public class CountryService
{
    private readonly HttpClient _httpClient;

    public CountryService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    public async Task<List<Country>> GetAllCountriesAsync()
    {
        var countries = await _httpClient.GetFromJsonAsync<List<Country>>("countries");

        if (countries == null)
        {
            return new List<Country>();
        }
        return countries.OrderBy(country => country.CountryName).ToList();
    }
}