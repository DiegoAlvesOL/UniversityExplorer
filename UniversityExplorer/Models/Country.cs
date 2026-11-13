using System.Text.Json.Serialization;

namespace UniversityExplorer.Models;

public class Country
{
    [JsonPropertyName("name")]
    public string CountryName { get; set; } =string.Empty;
    
    [JsonPropertyName("capital")]
    public string? CountryCapital { get; set; } 
    
    [JsonPropertyName("region")]
    public string Region { get; set; } =  string.Empty;
    
    [JsonPropertyName("population")]
    public long Population { get; set; }
    
    [JsonPropertyName("flag")]
    public string Flag { get; set; } =  string.Empty;
}