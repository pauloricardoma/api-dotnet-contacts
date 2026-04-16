using api_dotnet.Domain.Enums;

namespace api_dotnet.Application.DTOs;

public class CreateContactDto
{
    public required string Name { get; set; }
    public required DateTime BirthDate { get; set; }
    public required Gender Gender { get; set; }
}
