using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/system/ai-settings")]
[Authorize(Roles = "Admin")]
public class AISettingsController : ControllerBase
{
    private readonly IAISettingsService _aiSettingsService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _aiServiceUrl;

    public AISettingsController(
        IAISettingsService aiSettingsService,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _aiSettingsService = aiSettingsService;
        _httpClientFactory = httpClientFactory;
        _aiServiceUrl = configuration["AIService:BaseUrl"] ?? "http://localhost:5000";
    }

    [HttpGet]
    public async Task<IActionResult> GetSettings()
    {
        var settings = await _aiSettingsService.GetAISettingsRawAsync();
        return Ok(new ApiResponse<UpdateAISettingsRequestDto>
        {
            Success = true,
            Data = settings
        });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSettings([FromBody] UpdateAISettingsRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail { Code = "INVALID_REQUEST", Details = "Cấu hình không hợp lệ" }
            });
        }

        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        await _aiSettingsService.UpdateAISettingsAsync(dto, userId);
        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Cập nhật cấu hình AI thành công"
        });
    }

    [HttpPost("test-gemini")]
    public async Task<IActionResult> TestGemini([FromBody] TestGeminiRequestDto dto)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(15);

            var response = await httpClient.PostAsJsonAsync($"{_aiServiceUrl}/api/gemini/test", new
            {
                gemini_api_key = dto.GeminiApiKey,
                gemini_model = dto.GeminiModel
            });

            var rawResult = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(rawResult);
            var root = doc.RootElement;

            bool success = root.GetProperty("success").GetBoolean();
            if (success)
            {
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = root.TryGetProperty("message", out var m) ? m.GetString() ?? "Kết nối thành công!" : "Kết nối thành công!"
                });
            }
            else
            {
                return Ok(new ApiResponse<object>
                {
                    Success = false,
                    Message = root.TryGetProperty("error", out var err) ? err.GetString() ?? "Không thể kết nối!" : "Không thể kết nối!"
                });
            }
        }
        catch (Exception ex)
        {
            return Ok(new ApiResponse<object>
            {
                Success = false,
                Message = $"Không thể kết nối đến AI Service: {ex.Message}"
            });
        }
    }

    [HttpPost("ollama-status")]
    [AllowAnonymous] // Allow Doctor or other pages to check if local Ollama is running
    public async Task<IActionResult> CheckOllamaStatus([FromBody] CheckOllamaStatusRequestDto dto)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(5);

            var response = await httpClient.PostAsJsonAsync($"{_aiServiceUrl}/api/ollama/status", new
            {
                ollama_base_url = dto.OllamaBaseUrl
            });

            if (!response.IsSuccessStatusCode)
            {
                return Ok(new ApiResponse<object>
                {
                    Success = false,
                    Message = "AI Service không phản hồi."
                });
            }

            var result = await response.Content.ReadFromJsonAsync<OllamaStatusResponse>();
            return Ok(new ApiResponse<OllamaStatusResponse>
            {
                Success = true,
                Data = result
            });
        }
        catch (Exception ex)
        {
            return Ok(new ApiResponse<object>
            {
                Success = false,
                Message = $"Lỗi kết nối AI Service: {ex.Message}"
            });
        }
    }

    [HttpPost("ollama-model")]
    public async Task<IActionResult> DeleteOllamaModel([FromBody] DeleteOllamaModelRequestDto dto)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(15);

            var request = new HttpRequestMessage(HttpMethod.Delete, $"{_aiServiceUrl}/api/ollama/models")
            {
                Content = JsonContent.Create(new
                {
                    model = dto.Model,
                    ollama_base_url = dto.OllamaBaseUrl
                })
            };

            var response = await httpClient.SendAsync(request);
            var result = await response.Content.ReadFromJsonAsync<OllamaGenericResponse>();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return Ok(new { success = false, error = ex.Message });
        }
    }

    [HttpGet("service-url")]
    public IActionResult GetAiServiceUrl()
    {
        return Ok(new ApiResponse<string>
        {
            Success = true,
            Data = _aiServiceUrl
        });
    }
}

public class TestGeminiRequestDto
{
    public string GeminiApiKey { get; set; } = string.Empty;
    public string GeminiModel { get; set; } = string.Empty;
}

public class CheckOllamaStatusRequestDto
{
    public string OllamaBaseUrl { get; set; } = string.Empty;
}

public class DeleteOllamaModelRequestDto
{
    public string Model { get; set; } = string.Empty;
    public string OllamaBaseUrl { get; set; } = string.Empty;
}

public class OllamaStatusResponse
{
    public bool Success { get; set; }
    public bool Running { get; set; }
    public List<string> Installed_Models { get; set; } = new();
    public string Message { get; set; } = string.Empty;
}

public class OllamaGenericResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;
}
