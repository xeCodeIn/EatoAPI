using Eato.Api.DataContexts.DataModels.Order;
using Eato.Api.DataContexts.DataModels.Payment;
using Eato.Api.DataContexts.DataModels.Promotion;
using Eato.Api.DataContexts.DataModels.Review;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderEntity = Eato.Api.DataContexts.DataModels.Order.Order;

namespace Eato.Api.DataContexts.Configurations.Order;

public sealed class PaymentOrderConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasOne(payment => payment.Order)
            .WithMany()
            .HasForeignKey(payment => payment.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class CouponUsageOrderConfiguration : IEntityTypeConfiguration<CouponUsage>
{
    public void Configure(EntityTypeBuilder<CouponUsage> builder)
    {
        builder.HasOne(usage => usage.Order)
            .WithMany()
            .HasForeignKey(usage => usage.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ReviewOrderConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasOne(review => review.Order)
            .WithOne()
            .HasForeignKey<Review>(review => new { review.OrderId, review.RestaurantId })
            .HasPrincipalKey<OrderEntity>(order => new { order.OrderId, order.RestaurantId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class CommissionTransactionOrderConfiguration : IEntityTypeConfiguration<CommissionTransaction>
{
    public void Configure(EntityTypeBuilder<CommissionTransaction> builder)
    {
        builder.HasOne(transaction => transaction.Order)
            .WithMany()
            .HasForeignKey(transaction => new { transaction.OrderId, transaction.RestaurantId })
            .HasPrincipalKey(order => new { order.OrderId, order.RestaurantId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
