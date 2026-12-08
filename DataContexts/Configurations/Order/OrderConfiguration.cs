using Eato.Api.DataContexts.DataModels.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderEntity = Eato.Api.DataContexts.DataModels.Order.Order;

namespace Eato.Api.DataContexts.Configurations.Order;

public sealed class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        builder.HasAlternateKey(order => new { order.OrderId, order.RestaurantId });
        builder.HasOne(order => order.Customer)
            .WithMany()
            .HasForeignKey(order => order.CustomerUserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(order => order.Restaurant)
            .WithMany()
            .HasForeignKey(order => order.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(order => order.Subtotal).HasPrecision(18, 2);
        builder.Property(order => order.TaxTotal).HasPrecision(18, 2);
        builder.Property(order => order.DeliveryFee).HasPrecision(18, 2);
        builder.Property(order => order.PackagingCharge).HasPrecision(18, 2);
        builder.Property(order => order.PlatformFee).HasPrecision(18, 2);
        builder.Property(order => order.ServiceFee).HasPrecision(18, 2);
        builder.Property(order => order.DiscountTotal).HasPrecision(18, 2);
        builder.Property(order => order.Total).HasPrecision(18, 2);
        builder.Property(order => order.PickupLatitude).HasPrecision(10, 7);
        builder.Property(order => order.PickupLongitude).HasPrecision(10, 7);
        builder.Property(order => order.DeliveryLatitude).HasPrecision(10, 7);
        builder.Property(order => order.DeliveryLongitude).HasPrecision(10, 7);

        builder.HasIndex(order => order.OrderNumber).IsUnique();
        builder.HasIndex(order => new { order.CustomerUserId, order.PlacedAt });
        builder.HasIndex(order => new { order.RestaurantId, order.Status, order.PlacedAt });
        builder.ToTable("Orders", table =>
        {
            table.HasCheckConstraint("CK_Orders_Amounts", "\"Subtotal\" >= 0 AND \"TaxTotal\" >= 0 AND \"DeliveryFee\" >= 0 AND \"PackagingCharge\" >= 0 AND \"PlatformFee\" >= 0 AND \"ServiceFee\" >= 0 AND \"DiscountTotal\" >= 0 AND \"Total\" >= 0");
            table.HasCheckConstraint("CK_Orders_PickupLatitude", "\"PickupLatitude\" IS NULL OR (\"PickupLatitude\" >= -90 AND \"PickupLatitude\" <= 90)");
            table.HasCheckConstraint("CK_Orders_PickupLongitude", "\"PickupLongitude\" IS NULL OR (\"PickupLongitude\" >= -180 AND \"PickupLongitude\" <= 180)");
            table.HasCheckConstraint("CK_Orders_DeliveryLatitude", "\"DeliveryLatitude\" IS NULL OR (\"DeliveryLatitude\" >= -90 AND \"DeliveryLatitude\" <= 90)");
            table.HasCheckConstraint("CK_Orders_DeliveryLongitude", "\"DeliveryLongitude\" IS NULL OR (\"DeliveryLongitude\" >= -180 AND \"DeliveryLongitude\" <= 180)");
        });
    }
}
