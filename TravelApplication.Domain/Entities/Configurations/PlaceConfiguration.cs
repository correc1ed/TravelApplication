using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TravelApplication.Domain.Entities.Configurations;

/// <summary>
/// Конфигурация места
/// </summary>
public class PlaceConfiguration : IEntityTypeConfiguration<Place>
{
    public void Configure(EntityTypeBuilder<Place> builder)
    {
        builder.HasOne(p => p.Coordinate)
            .WithOne(c => c.Place)
            .HasForeignKey<Coordinate>(c => c.PlaceId);

        builder.HasOne(p => p.User)
            .WithMany(u => u.Places)
            .HasForeignKey(p => p.UserId);
    }
}
