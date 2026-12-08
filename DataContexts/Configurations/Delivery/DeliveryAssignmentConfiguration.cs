using Eato.Api.DataContexts.DataModels.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Delivery;

public sealed class DeliveryAssignmentConfiguration : IEntityTypeConfiguration<DeliveryAssignment>
{
    public void Configure(EntityTypeBuilder<DeliveryAssignment> builder)
    {
        builder.Property(assignment => assignment.Status)
            .HasDefaultValue(DeliveryAssignmentStatuses.Assigned);
        builder.Property(assignment => assignment.AssignedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.HasOne(assignment => assignment.Order)
            .WithMany(order => order.DeliveryAssignments)
            .HasForeignKey(assignment => assignment.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(assignment => assignment.DeliveryPartner)
            .WithMany(partner => partner.Assignments)
            .HasForeignKey(assignment => assignment.DeliveryPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(assignment => new { assignment.OrderId, assignment.AssignedAt });
        builder.HasIndex(assignment => new { assignment.DeliveryPartnerId, assignment.Status });
        builder.ToTable("DeliveryAssignments", table =>
            table.HasCheckConstraint(
                "CK_DeliveryAssignments_Status",
                "\"Status\" IN ('Assigned', 'Accepted', 'Rejected', 'ArrivedAtRestaurant', 'PickedUp', 'OnTheWay', 'ArrivedAtCustomer', 'Delivered', 'Cancelled')"));
    }
}
