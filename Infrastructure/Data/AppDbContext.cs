using api_dotnet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace api_dotnet.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Contact> Contacts => Set<Contact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contact>(entity =>
        {
            entity.ToTable("contacts");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).HasColumnName("id").HasDefaultValueSql("NEWID()");
            entity.Property(c => c.Name).HasColumnName("name").IsRequired().HasMaxLength(200);
            entity.Property(c => c.BirthDate).HasColumnName("birth_date").IsRequired();
            entity.Property(c => c.Gender).HasColumnName("gender").IsRequired();
            entity.Property(c => c.Active).HasColumnName("active").HasDefaultValue(true);
            entity.Ignore(c => c.Age);
        });
    }
}