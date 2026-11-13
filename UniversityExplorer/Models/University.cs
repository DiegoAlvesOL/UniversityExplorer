using System.Text.Json.Serialization;

namespace UniversityExplorer.Models;

public class University
{
    [JsonPropertyName("name")]
    public string UniversityName { get;  set; } = string.Empty;
    
    [JsonPropertyName("country")]
    public string Country { get;  set; } = string.Empty;
    
    [JsonPropertyName("web_pages")]
    public List<string> WebPages { get; set; } = new List<string>();

    [JsonPropertyName("domains")]
    public List<string> Domains { get; set; } = new List<string>();
}