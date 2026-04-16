using api_dotnet.Domain.Enums;

namespace api_dotnet.Application.DTOs;

public class ContactResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public Gender Gender { get; set; }
    public bool Active { get; set; }
    public int Age { get; set; }
}
