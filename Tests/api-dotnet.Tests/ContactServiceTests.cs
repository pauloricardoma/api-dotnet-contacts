using Moq;
using api_dotnet.Application.DTOs;
using api_dotnet.Application.Services;
using api_dotnet.Domain.Entities;
using api_dotnet.Domain.Enums;
using api_dotnet.Domain.Interfaces;

namespace api_dotnet.Tests;

public class ContactServiceTests
{
    private readonly Mock<IContactRepository> _repositoryMock;
    private readonly ContactService _service;

    public ContactServiceTests()
    {
        _repositoryMock = new Mock<IContactRepository>();
        _service = new ContactService(_repositoryMock.Object);
    }

    private static Contact MakeContact(string name = "John Doe", int yearsOld = 30) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        BirthDate = DateTime.Today.AddYears(-yearsOld),
        Gender = Gender.Male,
        Active = true,
    };

    [Fact]
    public async Task GetAllAsync_ShouldReturnMappedContacts()
    {
        var contacts = new List<Contact> { MakeContact("John"), MakeContact("Jane", 25) };
        _repositoryMock.Setup(r => r.GetAllActiveAsync()).ReturnsAsync(contacts);

        var result = (await _service.GetAllAsync()).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("John", result[0].Name);
        Assert.Equal("Jane", result[1].Name);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyWhenNoContacts()
    {
        _repositoryMock.Setup(r => r.GetAllActiveAsync()).ReturnsAsync(new List<Contact>());

        var result = await _service.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnContact_WhenFound()
    {
        var contact = MakeContact();
        _repositoryMock.Setup(r => r.GetActiveByIdAsync(contact.Id)).ReturnsAsync(contact);

        var result = await _service.GetByIdAsync(contact.Id);

        Assert.NotNull(result);
        Assert.Equal(contact.Name, result!.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        _repositoryMock.Setup(r => r.GetActiveByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Contact?)null);

        var result = await _service.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateAndReturnContact()
    {
        var dto = new CreateContactDto
        {
            Name = "John Doe",
            BirthDate = DateTime.Today.AddYears(-30),
            Gender = Gender.Male,
        };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Contact>()))
            .ReturnsAsync((Contact c) => c);

        var result = await _service.CreateAsync(dto);

        Assert.Equal("John Doe", result.Name);
        Assert.Equal(30, result.Age);
        _repositoryMock.Verify(r => r.CreateAsync(It.IsAny<Contact>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenContactIsUnder18()
    {
        var dto = new CreateContactDto
        {
            Name = "Young Person",
            BirthDate = DateTime.Today.AddYears(-10),
            Gender = Gender.Male,
        };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Contact>()))
            .ReturnsAsync((Contact c) => c);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateAndReturnContact()
    {
        var contact = MakeContact();
        _repositoryMock.Setup(r => r.GetActiveByIdAsync(contact.Id)).ReturnsAsync(contact);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Contact>())).ReturnsAsync((Contact c) => c);

        var dto = new UpdateContactDto { Name = "Updated Name" };
        var result = await _service.UpdateAsync(contact.Id, dto);

        Assert.NotNull(result);
        Assert.Equal("Updated Name", result!.Name);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenNotFound()
    {
        _repositoryMock.Setup(r => r.GetActiveByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Contact?)null);

        var result = await _service.UpdateAsync(Guid.NewGuid(), new UpdateContactDto { Name = "Test" });

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrow_WhenUpdateMakesContactUnder18()
    {
        var contact = MakeContact();
        _repositoryMock.Setup(r => r.GetActiveByIdAsync(contact.Id)).ReturnsAsync(contact);

        var dto = new UpdateContactDto { BirthDate = DateTime.Today.AddYears(-10) };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateAsync(contact.Id, dto));
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldToggleStatus()
    {
        var contact = MakeContact();
        _repositoryMock.Setup(r => r.GetActiveByIdAsync(contact.Id)).ReturnsAsync(contact);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Contact>())).ReturnsAsync((Contact c) => c);

        var result = await _service.UpdateStatusAsync(contact.Id, new UpdateContactStatusDto { Active = false });

        Assert.NotNull(result);
        Assert.False(result!.Active);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenContactExists()
    {
        var contact = MakeContact();
        _repositoryMock.Setup(r => r.GetActiveByIdAsync(contact.Id)).ReturnsAsync(contact);

        var result = await _service.DeleteAsync(contact.Id);

        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(contact.Id), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenContactNotFound()
    {
        _repositoryMock.Setup(r => r.GetActiveByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Contact?)null);

        var result = await _service.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
    }
}