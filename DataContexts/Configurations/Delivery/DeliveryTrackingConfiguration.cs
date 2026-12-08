using Eato.Api.DataContexts.DataModels.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Delivery;

public sealed class DeliveryTrackingConfiguration : IEntityTypeConfiguration<DeliveryTracking>
{
    public void Configure(EntityTypeBuilder<DeliveryTracking> builder)
    {
        builder.HasOne(tracking => tracking.DeliveryAssignment)
            .WithMany(assignment => assignment.Tracking)
            .HasForeignKey(tracking => tracking.DeliveryAssignmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(tracking => tracking.Latitude).HasPrecision(10, 7);
        builder.Property(tracking => tracking.Longitude).HasPrecision(10, 7);
        builder.Property(tracking => tracking.AccuracyMeters).HasPrecision(10, 2);
        builder.Property(tracking => tracking.RecordedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.HasIndex(tracking => new { tracking.DeliveryAssignmentId, tracking.RecordedAt })
            .IsDescending(false, true);
        builder.ToTable("DeliveryTracking", table =>
        {
            table.HasCheckConstraint("CK_DeliveryTracking_Latitude", "\"Latitude\" >= -90 AND \"Latitude\" <= 90");
            table.HasCheckConstraint("CK_DeliveryTracking_Longitude", "\"Longitude\" >= -180 AND \"Longitude\" <= 180");
            table.HasCheckConstraint("CK_DeliveryTracking_Accuracy", "\"AccuracyMeters\" IS NULL OR \"AccuracyMeters\" >= 0");
        });
    }
}
