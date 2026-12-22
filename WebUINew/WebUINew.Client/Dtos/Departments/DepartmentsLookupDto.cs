namespace WebUINew.Client.Dtos.Departments;

public record DepartmentsLookupDto(IList<DepartmentLookupDto> Departments)
{
    public DepartmentsLookupDto() : this([])
    {
    }
}