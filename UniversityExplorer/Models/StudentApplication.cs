using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace UniversityExplorer.Models;

public class StudentApplication
{
    
    [JsonPropertyName("id")]
    public int Id { get; set; }

    
    [JsonPropertyName("studentName")]
    [Required(ErrorMessage = "Student name is required.")]
    public string StudentName { get; set; } = string.Empty;
    
    [JsonPropertyName("email")]
    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

 
    [JsonPropertyName("country")]
    [Required(ErrorMessage = "Country is required.")]
    public string Country { get; set; } = string.Empty;

 
    [JsonPropertyName("university")]
    [Required(ErrorMessage = "University name is required.")]
    public string UniversityName { get; set; } = string.Empty;

 
    [JsonPropertyName("course")]
    [Required(ErrorMessage = "Course name is required.")]
    public string CourseName { get; set; } = string.Empty;

 
    [JsonPropertyName("personalStatement")]
    public string PersonalStatement { get; set; } = string.Empty;
}