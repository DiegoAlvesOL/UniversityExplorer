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
        // That await is just to display the loading screen
        // await Task.Delay(4000);
        var countries = await _httpClient.GetFromJsonAsync<List<Country>>("countries");

        if (countries == null)
        {
            return new List<Country>();
        }
        return countries.OrderBy(country => country.CountryName).ToList();
    }
}