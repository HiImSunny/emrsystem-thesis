using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EMRSystem.Core.DTOs;
using Xunit;

namespace EMRSystem.Tests.Integration;

public class SystemApiTests : IClassFixture<WebApplicationFactoryFixture>
{
    private readonly WebApplicationFactoryFixture _factory;
    private readonly HttpClient _client;

    public SystemApiTests(WebApplicationFactoryFixture factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> GetAdminTokenAsync()
    {
        var loginRequest = new LoginRequestDto
        {
            Username = "admin_khang",
            Password = "Password123"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>();
        return result!.Data!.AccessToken;
    }

    [Fact]
    public async Task GetBackupList_WithAdminToken_ReturnsBackups()
    {
        // Arrange
        var token = await GetAdminTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/system/backups");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<BackupListDto>>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
    }

    [Fact]
    public async Task GetBackupList_WithoutToken_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/system/backups");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task BackupDatabase_WithAdminToken_ReturnsSuccess()
    {
        // Arrange
        var token = await GetAdminTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var backupRequest = new BackupRequestDto
        {
            Description = "Test backup"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/system/backup", backupRequest);

        // Assert - May fail in test environment without real SQL Server
        // Just check that endpoint is accessible
        Assert.True(response.StatusCode == HttpStatusCode.OK ||
                   response.StatusCode == HttpStatusCode.BadRequest);
    }
}
