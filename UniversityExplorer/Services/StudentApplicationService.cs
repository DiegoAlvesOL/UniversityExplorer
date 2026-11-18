
using System.Net;
using System.Net.Http.Json;
using UniversityExplorer.Models;

namespace UniversityExplorer.Services;

public class StudentApplicationService
{
    private readonly HttpClient _httpClient;

    
    public StudentApplicationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    public async Task<List<StudentApplication>> GetAllAsync()
    {
        var applications = await _httpClient.GetFromJsonAsync<List<StudentApplication>>("studentapplication");

        return applications ?? new List<StudentApplication>();
    }
    
    public async Task<StudentApplication?> GetByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"studentapplication/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<StudentApplication>();
    }
    
    public async Task CreateAsync(StudentApplication application)
    {
        var response = await _httpClient.PostAsJsonAsync("studentapplication", application);
        response.EnsureSuccessStatusCode();
    }
    
    public async Task UpdateAsync(int id, StudentApplication application)
    {
        var response = await _httpClient.PutAsJsonAsync($"studentapplication/{id}", application);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"studentapplication/{id}");
        response.EnsureSuccessStatusCode();
    }
}