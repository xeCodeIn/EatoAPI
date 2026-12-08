using Eato.Api.DataContexts.DataModels.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Order;

public sealed class OrderCancellationConfiguration : IEntityTypeConfiguration<OrderCancellation>
{
    public void Configure(EntityTypeBuilder<OrderCancellation> builder)
    {
        builder.HasOne(cancellation => cancellation.Order)
            .WithOne()
            .HasForeignKey<OrderCancellation>(cancellation => cancellation.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(cancellation => cancellation.RequestedByUser)
            .WithMany()
            .HasForeignKey(cancellation => cancellation.RequestedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(cancellation => cancellation.OrderId).IsUnique();
        builder.ToTable("OrderCancellations", table =>
            table.HasCheckConstraint("CK_OrderCancellations_RefundAmount", "\"RefundAmount\" IS NULL OR \"RefundAmount\" >= 0"));
    }
}
