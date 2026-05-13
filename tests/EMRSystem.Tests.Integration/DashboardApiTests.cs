using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EMRSystem.Core.DTOs;
using Xunit;

namespace EMRSystem.Tests.Integration;

public class DashboardApiTests : IClassFixture<WebApplicationFactoryFixture>
{
    private readonly WebApplicationFactoryFixture _factory;
    private readonly HttpClient _client;

    public DashboardApiTests(WebApplicationFactoryFixture factory)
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
    public async Task GetDashboardStats_WithAdminToken_ReturnsStats()
    {
        // Arrange
        var token = await GetAdminTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/dashboard/stats");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<DashboardStatsDto>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.NotNull(result.Data.SystemHealth);
        Assert.True(result.Data.TotalActiveUsers >= 0);
    }

    [Fact]
    public async Task GetDashboardStats_WithoutToken_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/dashboard/stats");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
