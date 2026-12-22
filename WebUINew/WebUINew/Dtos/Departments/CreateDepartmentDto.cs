namespace WebUINew.Dtos.Departments;

public record CreateDepartmentDto(string Name, decimal Budget, DateTime StartDate, int InstructorId);
