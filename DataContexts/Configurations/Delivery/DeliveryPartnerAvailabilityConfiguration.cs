using Eato.Api.DataContexts.DataModels.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Delivery;

public sealed class DeliveryPartnerAvailabilityConfiguration : IEntityTypeConfiguration<DeliveryPartnerAvailability>
{
    public void Configure(EntityTypeBuilder<DeliveryPartnerAvailability> builder)
    {
        builder.HasOne(availability => availability.DeliveryPartner)
            .WithMany(partner => partner.Availability)
            .HasForeignKey(availability => availability.DeliveryPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(availability => new { availability.DeliveryPartnerId, availability.IsAvailable, availability.AvailableFrom });
        builder.ToTable("DeliveryPartnerAvailability", table =>
            table.HasCheckConstraint("CK_DeliveryPartnerAvailability_Period", "\"AvailableUntil\" IS NULL OR \"AvailableUntil\" > \"AvailableFrom\""));
    }
}
