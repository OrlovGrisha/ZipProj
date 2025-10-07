using System.Net;
using System.Net.Http.Json;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json;
using ArchiveClient.Models;

namespace ArchiveClient.Services;

public class ArchiveService
{
    private readonly HttpClient _httpClient;

    public ArchiveService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("http://localhost:8080");
    }

    public async Task<string[]> GetFilesAsync()
    {
        var response = await _httpClient.GetAsync("/File/files");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<string[]>() ?? [];
    }

    public async Task<string> CreateArchiveAsync(string[] files)
    {
        var response = await _httpClient.PostAsJsonAsync("/File/archive", files);
        
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadAsStringAsync();
        }
        
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var errorMessage = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Bad request: {errorMessage}", null, response.StatusCode);
        }
        
        throw new HttpRequestException($"HTTP Error: {response.StatusCode}", null, response.StatusCode);
    }

    public async Task<string> GetStatusAsync(Guid archiveId)
    {
        var response = await _httpClient.GetAsync($"/File/status/{archiveId}");
        
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadAsStringAsync();
        }
        
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var errorMessage = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Bad request: {errorMessage}", null, response.StatusCode);
        }
        
        throw new HttpRequestException($"HTTP Error: {response.StatusCode}", null, response.StatusCode);
    }

    public async Task DownloadArchiveAsync(Guid archiveId)
    {
        var archivesFolder = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Archives");
        
        var response = await _httpClient.GetAsync($"/File/download/{archiveId}");

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var errorMessage = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Bad request: {errorMessage}", null, response.StatusCode);
        }

        var fileName = $"archive-{archiveId}.zip";
        var fullPath = Path.Combine(archivesFolder, fileName);
        
        await using var stream = await response.Content.ReadAsStreamAsync();
        await using var fileStream = File.Create(fullPath);
        await stream.CopyToAsync(fileStream);
    }
}