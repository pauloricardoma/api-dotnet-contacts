using api_dotnet.Domain.Entities;
using api_dotnet.Domain.Interfaces;
using api_dotnet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace api_dotnet.Infrastructure.Repositories;

public class ContactRepository : IContactRepository
{
    private readonly AppDbContext _context;

    public ContactRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Contact>> GetAllActiveAsync()
    {
        return await _context.Contacts.Where(c => c.Active).ToListAsync();
    }

    public async Task<Contact?> GetActiveByIdAsync(Guid id)
    {
        return await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id && c.Active);
    }

    public async Task<Contact> CreateAsync(Contact contact)
    {
        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();
        return contact;
    }

    public async Task<Contact> UpdateAsync(Contact contact)
    {
        _context.Contacts.Update(contact);
        await _context.SaveChangesAsync();
        return contact;
    }

    public async Task DeleteAsync(Guid id)
    {
        var contact = await _context.Contacts.FindAsync(id);
        if (contact != null)
        {
            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
        }
    }
}