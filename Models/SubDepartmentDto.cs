namespace medmaptr_frontend.Models;

public class SubDepartmentDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Code { get; set; }
    public int MainDepartmentId { get; set; }
}
