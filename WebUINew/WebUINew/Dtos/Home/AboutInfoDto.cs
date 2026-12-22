namespace WebUINew.Dtos.Home;

public record AboutInfoDto(IEnumerable<EnrollmentDateGroupDto> Items)
{
    public AboutInfoDto() : this([])
    {
    }
}