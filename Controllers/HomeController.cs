using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using medmaptr_frontend.Models;
using medmaptr_frontend.Services;
namespace medmaptr_frontend.Controllers;

public class HomeController : Controller
{
    private readonly BackendApiClient _backendApiClient;

    public HomeController(BackendApiClient backendApiClient)
    {
        _backendApiClient = backendApiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var departments = await _backendApiClient.GetDepartmentsAsync(cancellationToken);
        var selectedDepartmentId = departments.FirstOrDefault()?.Id;

        var subDepartments = selectedDepartmentId.HasValue
            ? await _backendApiClient.GetSubDepartmentsByDepartmentAsync(selectedDepartmentId.Value, cancellationToken)
            : Array.Empty<SubDepartmentDto>();

        var viewModel = new HomeIndexViewModel
        {
            Departments = departments,
            SubDepartments = subDepartments,
            SelectedDepartmentId = selectedDepartmentId,
            BackendBaseUrl = _backendApiClient.BaseAddress?.ToString().TrimEnd('/') ?? string.Empty
        };

        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
