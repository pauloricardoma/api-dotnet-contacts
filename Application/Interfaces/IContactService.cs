using api_dotnet.Application.DTOs;

namespace api_dotnet.Application.Interfaces;

public interface IContactService
{
    Task<IEnumerable<ContactResponseDto>> GetAllAsync();
    Task<ContactResponseDto?> GetByIdAsync(Guid id);
    Task<ContactResponseDto> CreateAsync(CreateContactDto dto);
    Task<ContactResponseDto?> UpdateAsync(Guid id, UpdateContactDto dto);
    Task<ContactResponseDto?> UpdateStatusAsync(Guid id, UpdateContactStatusDto dto);
    Task<bool> DeleteAsync(Guid id);
}
