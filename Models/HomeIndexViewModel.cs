namespace medmaptr_frontend.Models;

public class HomeIndexViewModel
{
    public IReadOnlyCollection<DepartmentDto> Departments { get; set; } = Array.Empty<DepartmentDto>();
    public IReadOnlyCollection<SubDepartmentDto> SubDepartments { get; set; } = Array.Empty<SubDepartmentDto>();
    public int? SelectedDepartmentId { get; set; }
    public string BackendBaseUrl { get; set; } = string.Empty;
}
