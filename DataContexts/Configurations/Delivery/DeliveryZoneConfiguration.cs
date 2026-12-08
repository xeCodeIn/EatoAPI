using Eato.Api.DataContexts.DataModels.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Delivery;

public sealed class DeliveryZoneConfiguration : IEntityTypeConfiguration<DeliveryZone>
{
    public void Configure(EntityTypeBuilder<DeliveryZone> builder)
    {
        builder.HasOne(zone => zone.Restaurant)
            .WithMany()
            .HasForeignKey(zone => zone.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(zone => zone.RadiusKilometers).HasPrecision(18, 4);
        builder.HasIndex(zone => new { zone.RestaurantId, zone.Name }).IsUnique();
        builder.ToTable("DeliveryZones", table =>
            table.HasCheckConstraint("CK_DeliveryZones_Radius", "\"RadiusKilometers\" IS NULL OR \"RadiusKilometers\" > 0"));
    }
}
