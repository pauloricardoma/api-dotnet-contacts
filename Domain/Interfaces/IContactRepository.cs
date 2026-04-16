using api_dotnet.Domain.Entities;

namespace api_dotnet.Domain.Interfaces;

public interface IContactRepository
{
    Task<IEnumerable<Contact>> GetAllActiveAsync();
    Task<Contact?> GetActiveByIdAsync(Guid id);
    Task<Contact> CreateAsync(Contact contact);
    Task<Contact> UpdateAsync(Contact contact);
    Task DeleteAsync(Guid id);
}
