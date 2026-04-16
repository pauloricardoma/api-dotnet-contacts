using api_dotnet.Application.DTOs;
using api_dotnet.Domain.Entities;

namespace api_dotnet.Application.Mappings;

public static class ContactMapping
{
    public static ContactResponseDto ToResponse(this Contact contact)
    {
        return new ContactResponseDto
        {
            Id = contact.Id,
            Name = contact.Name,
            BirthDate = contact.BirthDate,
            Gender = contact.Gender,
            Active = contact.Active,
            Age = contact.Age,
        };
    }

    public static Contact ToEntity(this CreateContactDto dto)
    {
        return new Contact
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            BirthDate = dto.BirthDate,
            Gender = dto.Gender,
        };
    }
}
