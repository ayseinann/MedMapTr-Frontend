using System.Net.Http.Json;
using medmaptr_frontend.Models;
namespace medmaptr_frontend.Services;

public class BackendApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BackendApiClient> _logger;

    public BackendApiClient(HttpClient httpClient, ILogger<BackendApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public Uri? BaseAddress => _httpClient.BaseAddress;

    public async Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync(CancellationToken cancellationToken = default)
    {
        if (_httpClient.BaseAddress is null)
        {
            _logger.LogWarning("Backend base URL is not configured.");
            return Array.Empty<DepartmentDto>();
        }

        try
        {
            var departments = await _httpClient.GetFromJsonAsync<List<DepartmentDto>>("api/departments", cancellationToken);
            return (IReadOnlyList<DepartmentDto>)(departments ?? new List<DepartmentDto>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch departments from the backend API.");
            return Array.Empty<DepartmentDto>();
        }
    }

    public async Task<IReadOnlyList<SubDepartmentDto>> GetSubDepartmentsByDepartmentAsync(
        int departmentId,
        CancellationToken cancellationToken = default)
    {
        if (_httpClient.BaseAddress is null)
        {
            _logger.LogWarning("Backend base URL is not configured.");
            return Array.Empty<SubDepartmentDto>();
        }

        try
        {
            var subs = await _httpClient.GetFromJsonAsync<List<SubDepartmentDto>>(
                $"api/departments/{departmentId}/subdepartments",
                cancellationToken);

            return (IReadOnlyList<SubDepartmentDto>)(subs ?? new List<SubDepartmentDto>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch sub-departments for department {DepartmentId}", departmentId);
            return Array.Empty<SubDepartmentDto>();
        }
    }
}
