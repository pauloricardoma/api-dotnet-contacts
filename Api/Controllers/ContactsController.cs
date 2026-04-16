using Microsoft.AspNetCore.Mvc;
using api_dotnet.Application.DTOs;
using api_dotnet.Application.Interfaces;

namespace api_dotnet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactsController : ControllerBase
{
    private readonly IContactService _contactService;

    public ContactsController(IContactService contactService)
    {
        _contactService = contactService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var contacts = await _contactService.GetAllAsync();
        return Ok(contacts);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var contact = await _contactService.GetByIdAsync(id);
        if (contact is null) return NotFound();
        return Ok(contact);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContactDto dto)
    {
        var contact = await _contactService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = contact.Id }, contact);
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateContactDto dto)
    {
        var contact = await _contactService.UpdateAsync(id, dto);
        if (contact is null) return NotFound();
        return Ok(contact);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateContactStatusDto dto)
    {
        var contact = await _contactService.UpdateStatusAsync(id, dto);
        if (contact is null) return NotFound();
        return Ok(contact);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _contactService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
