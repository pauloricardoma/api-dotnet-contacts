using api_dotnet.Application.DTOs;
using api_dotnet.Application.Interfaces;
using api_dotnet.Application.Mappings;
using api_dotnet.Domain.Entities;
using api_dotnet.Domain.Interfaces;

namespace api_dotnet.Application.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository _repository;

    public ContactService(IContactRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ContactResponseDto>> GetAllAsync()
    {
        var contacts = await _repository.GetAllActiveAsync();
        return contacts.Select(c => c.ToResponse());
    }

    public async Task<ContactResponseDto?> GetByIdAsync(Guid id)
    {
        var contact = await _repository.GetActiveByIdAsync(id);
        return contact?.ToResponse();
    }

    public async Task<ContactResponseDto> CreateAsync(CreateContactDto dto)
    {
        if (Contact.CalculateAge(dto.BirthDate) < 18)
            throw new ArgumentException("Contact must be at least 18 years old.");

        var contact = dto.ToEntity();
        var created = await _repository.CreateAsync(contact);
        return created.ToResponse();
    }

    public async Task<ContactResponseDto?> UpdateAsync(Guid id, UpdateContactDto dto)
    {
        if (dto.BirthDate.HasValue && Contact.CalculateAge(dto.BirthDate.Value) < 18)
            throw new ArgumentException("Contact must be at least 18 years old.");

        var contact = await _repository.GetActiveByIdAsync(id);
        if (contact is null) return null;

        if (dto.Name is not null) contact.Name = dto.Name;
        if (dto.BirthDate.HasValue) contact.BirthDate = dto.BirthDate.Value;
        if (dto.Gender.HasValue) contact.Gender = dto.Gender.Value;

        var updated = await _repository.UpdateAsync(contact);
        return updated.ToResponse();
    }

    public async Task<ContactResponseDto?> UpdateStatusAsync(Guid id, UpdateContactStatusDto dto)
    {
        var contact = await _repository.GetActiveByIdAsync(id);
        if (contact is null) return null;

        contact.Active = dto.Active;

        var updated = await _repository.UpdateAsync(contact);
        return updated.ToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var contact = await _repository.GetActiveByIdAsync(id);
        if (contact is null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}
