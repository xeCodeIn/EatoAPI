using Eato.Api.DataContexts.DataModels.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Order;

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasAlternateKey(item => new { item.OrderItemId, item.RestaurantId });
        builder.HasOne(item => item.Order)
            .WithMany(order => order.Items)
            .HasForeignKey(item => new { item.OrderId, item.RestaurantId })
            .HasPrincipalKey(order => new { order.OrderId, order.RestaurantId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(item => item.MenuItem)
            .WithMany()
            .HasForeignKey(item => new { item.MenuItemId, item.RestaurantId })
            .HasPrincipalKey(menuItem => new { menuItem.MenuItemId, menuItem.RestaurantId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(item => item.MenuItemVariant)
            .WithMany()
            .HasForeignKey(item => new { item.MenuItemVariantId, item.MenuItemId })
            .HasPrincipalKey(variant => new { variant.MenuItemVariantId, variant.MenuItemId })
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(item => item.UnitPrice).HasPrecision(18, 2);
        builder.Property(item => item.LineTotal).HasPrecision(18, 2);
        builder.HasIndex(item => item.OrderId);
        builder.ToTable("OrderItems", table =>
        {
            table.HasCheckConstraint("CK_OrderItems_Quantity", "\"Quantity\" > 0");
            table.HasCheckConstraint("CK_OrderItems_Prices", "\"UnitPrice\" >= 0 AND \"LineTotal\" >= 0");
        });
    }
}
