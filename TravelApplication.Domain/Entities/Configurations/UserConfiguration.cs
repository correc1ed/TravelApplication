using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TravelApplication.Domain.Entities.Configurations;

/// <summary>
/// Конфигурация пользователя
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasData(
            new User
            {
                Id = Guid.Parse(""),
                Email = "admin@mail.com",
                Name = "admin",
                Password = "5GdobIyYcZyYgDHpajTBEnEXG9UvjknIT6eRbEUFf4Y6PpjoysegWvTp8gGcgQC/",
                Places = new List<Place>(),
            });
    }
}
