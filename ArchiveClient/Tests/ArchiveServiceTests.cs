using System.Net;
using System.Text;
using System.Text.Json;
using ArchiveClient.Services;
using Moq;
using Moq.Protected;

namespace ArchiveClient.Tests;

public class ArchiveServiceTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly ArchiveService _archiveService;

    public ArchiveServiceTests()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("http://localhost:5216")
        };
        _archiveService = new ArchiveService(_httpClient);
    }

    private void SetupHttpResponse(HttpResponseMessage response)
    {
        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(response);
    }

    [Fact]
    public async Task GetFilesAsync_ShouldReturnFiles_WhenSuccess()
    {
        // Arrange
        var expectedFiles = new[] { "file1.txt", "file2.pdf" };
        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(JsonSerializer.Serialize(expectedFiles), Encoding.UTF8, "application/json")
        };
        SetupHttpResponse(response);

        // Act
        var result = await _archiveService.GetFilesAsync();

        // Assert
        Assert.Equal(expectedFiles, result);
    }

    [Fact]
    public async Task GetFilesAsync_ShouldThrowException_WhenServerError()
    {
        // Arrange
        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.InternalServerError
        };
        SetupHttpResponse(response);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => _archiveService.GetFilesAsync());
    }

    [Fact]
    public async Task CreateArchiveAsync_ShouldReturnArchiveId_WhenSuccess()
    {
        // Arrange
        var archiveId = "123e4567-e89b-12d3-a456-426614174000";
        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent($"\"{archiveId}\"", Encoding.UTF8, "application/json")
        };
        SetupHttpResponse(response);

        // Act
        var result = await _archiveService.CreateArchiveAsync(new[] { "file1.txt" });
        result = result.Trim('"');
        
        // Assert
        Assert.Equal(archiveId, result);
    }

    [Fact]
    public async Task CreateArchiveAsync_ShouldThrowException_WhenBadRequest()
    {
        // Arrange
        var errorMessage = "File not found";
        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.BadRequest,
            Content = new StringContent(errorMessage)
        };
        SetupHttpResponse(response);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => _archiveService.CreateArchiveAsync(new[] { "file1.txt" }));
        
        Assert.Contains(errorMessage, exception.Message);
    }

    [Fact]
    public async Task GetStatusAsync_ShouldReturnStatus_WhenSuccess()
    {
        // Arrange
        var status = "Completed";
        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent($"\"{status}\"", Encoding.UTF8, "application/json")
        };
        SetupHttpResponse(response);

        // Act
        var result = await _archiveService.GetStatusAsync(Guid.NewGuid());
        result = result.Trim('"');

        // Assert
        Assert.Equal(status, result);
    }

    [Fact]
    public async Task GetStatusAsync_ShouldHandleStringStatus()
    {
        // Arrange
        var status = "InProgress";
        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(status, Encoding.UTF8, "application/json")
        };
        SetupHttpResponse(response);

        // Act
        var result = await _archiveService.GetStatusAsync(Guid.NewGuid());

        // Assert
        Assert.Equal(status, result);
    }

    [Fact]
    public async Task GetStatusAsync_ShouldThrowException_WhenNotFound()
    {
        // Arrange
        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.NotFound
        };
        SetupHttpResponse(response);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => _archiveService.GetStatusAsync(Guid.NewGuid()));
    }
}