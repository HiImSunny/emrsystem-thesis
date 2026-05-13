using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EMRSystem.Core.DTOs;
using Xunit;

namespace EMRSystem.Tests.Integration;

public class PrescriptionsApiTests : IClassFixture<WebApplicationFactoryFixture>
{
    private readonly WebApplicationFactoryFixture _factory;
    private readonly HttpClient _client;

    public PrescriptionsApiTests(WebApplicationFactoryFixture factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> GetDoctorTokenAsync()
    {
        var loginRequest = new LoginRequestDto
        {
            Username = "doctor_nguyen",
            Password = "Password123"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>();
        return result!.Data!.AccessToken;
    }

    [Fact]
    public async Task CreatePrescription_WithValidData_ReturnsPrescription()
    {
        // Arrange
        var token = await GetDoctorTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createRequest = new CreatePrescriptionDto
        {
            RecordId = 1,
            DoctorId = 1,
            Notes = "Rest and hydration",
            Details = new List<CreatePrescriptionDetailDto>
            {
                new CreatePrescriptionDetailDto
                {
                    MedicineId = 1,
                    Dosage = "500mg",
                    Frequency = "3 times daily",
                    Duration = 5,
                    Quantity = 15,
                    Instructions = "Take after meals"
                }
            }
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/prescriptions", createRequest);
        var responseBody = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.True(response.StatusCode == HttpStatusCode.Created, $"Unexpected status: {response.StatusCode}. Body: {responseBody}");

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<PrescriptionDto>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.NotEmpty(result.Data.PrescriptionCode);
        Assert.StartsWith("RX", result.Data.PrescriptionCode);
        Assert.Single(result.Data.Details);
    }

    [Fact]
    public async Task CreatePrescription_WithoutToken_ReturnsUnauthorized()
    {
        // Arrange
        var createRequest = new CreatePrescriptionDto
        {
            RecordId = 2,
            DoctorId = 1,
            Details = new List<CreatePrescriptionDetailDto>()
        };

        using var client = _factory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync("/api/prescriptions", createRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetPrescription_WithValidId_ReturnsPrescription()
    {
        // Arrange
        var token = await GetDoctorTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // First create a prescription
        var createRequest = new CreatePrescriptionDto
        {
            RecordId = 3,
            DoctorId = 1,
            Notes = "Test prescription",
            Details = new List<CreatePrescriptionDetailDto>
            {
                new CreatePrescriptionDetailDto
                {
                    MedicineId = 1,
                    Dosage = "100mg",
                    Frequency = "Once daily",
                    Duration = 7,
                    Quantity = 7
                }
            }
        };

        var createResponse = await _client.PostAsJsonAsync("/api/prescriptions", createRequest);
        var createBody = await createResponse.Content.ReadAsStringAsync();
        Assert.True(createResponse.IsSuccessStatusCode, $"Prescription creation failed: {createResponse.StatusCode}. Body: {createBody}");
        var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<PrescriptionDto>>();
        var prescriptionId = createResult!.Data!.PrescriptionId;

        // Act
        var response = await _client.GetAsync($"/api/prescriptions/{prescriptionId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<PrescriptionDto>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal(prescriptionId, result.Data!.PrescriptionId);
    }
}
