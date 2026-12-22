namespace WebUINew.Client.Dtos.Instructors;

public record InstructorsLookupDto(IList<InstructorLookupDto> Instructors)
{
    public InstructorsLookupDto() : this([])
    {
    }
}