using Eato.Api.DataContexts.DataModels.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Delivery;

public sealed class DeliveryChargeConfiguration : IEntityTypeConfiguration<DeliveryCharge>
{
    public void Configure(EntityTypeBuilder<DeliveryCharge> builder)
    {
        builder.HasOne(charge => charge.DeliveryZone)
            .WithMany(zone => zone.Charges)
            .HasForeignKey(charge => charge.DeliveryZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(charge => charge.MinimumOrderAmount).HasPrecision(18, 2);
        builder.Property(charge => charge.DeliveryFee).HasPrecision(18, 2);
        builder.Property(charge => charge.FreeDeliveryThreshold).HasPrecision(18, 2);
        builder.HasIndex(charge => new { charge.DeliveryZoneId, charge.IsActive, charge.EffectiveFrom });
        builder.ToTable("DeliveryCharges", table =>
        {
            table.HasCheckConstraint("CK_DeliveryCharges_Amounts", "\"MinimumOrderAmount\" >= 0 AND \"DeliveryFee\" >= 0 AND (\"FreeDeliveryThreshold\" IS NULL OR \"FreeDeliveryThreshold\" >= 0)");
            table.HasCheckConstraint("CK_DeliveryCharges_EffectivePeriod", "\"EffectiveUntil\" IS NULL OR \"EffectiveUntil\" > \"EffectiveFrom\"");
        });
    }
}
