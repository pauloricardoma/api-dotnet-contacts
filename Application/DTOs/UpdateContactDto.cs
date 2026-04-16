using api_dotnet.Domain.Enums;

namespace api_dotnet.Application.DTOs;

public class UpdateContactDto
{
    public string? Name { get; set; }
    public DateTime? BirthDate { get; set; }
    public Gender? Gender { get; set; }
}
