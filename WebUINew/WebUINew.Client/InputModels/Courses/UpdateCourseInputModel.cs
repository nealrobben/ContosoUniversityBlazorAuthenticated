namespace WebUINew.Client.InputModels.Courses;

public class UpdateCourseInputModel
{
    public int? CourseID { get; set; }

    public string Title { get; set; }

    public int Credits { get; set; }

    public int DepartmentID { get; set; }
}
