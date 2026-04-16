using api_dotnet.Domain.Enums;

namespace api_dotnet.Domain.Entities;

public class Contact
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required DateTime BirthDate { get; set; }
    public required Gender Gender { get; set; }
    public bool Active { get; set; } = true;

    public int Age => CalculateAge(BirthDate);

    public static int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;

        if (birthDate.Date > today.AddYears(-age))
            age--;

        return age;
    }
}
