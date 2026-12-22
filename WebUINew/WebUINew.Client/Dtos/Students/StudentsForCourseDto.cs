namespace WebUINew.Client.Dtos.Students;

public record StudentsForCourseDto(IList<StudentForCourseDto> Students)
{
    public StudentsForCourseDto() : this([])
    {
    }
}