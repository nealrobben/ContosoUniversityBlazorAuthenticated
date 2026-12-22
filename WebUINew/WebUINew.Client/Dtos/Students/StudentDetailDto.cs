namespace WebUINew.Client.Dtos.Students;

public record StudentDetailDto(int StudentID, string LastName, string FirstName, DateTime EnrollmentDate, string ProfilePictureName, List<StudentDetailEnrollmentDto> Enrollments);
