using Eato.Api.DataContexts.DataModels.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Order;

public sealed class OrderItemAddOnConfiguration : IEntityTypeConfiguration<OrderItemAddOn>
{
    public void Configure(EntityTypeBuilder<OrderItemAddOn> builder)
    {
        builder.HasOne(addOn => addOn.OrderItem)
            .WithMany(item => item.AddOns)
            .HasForeignKey(addOn => new { addOn.OrderItemId, addOn.RestaurantId })
            .HasPrincipalKey(item => new { item.OrderItemId, item.RestaurantId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(addOn => addOn.AddOn)
            .WithMany()
            .HasForeignKey(addOn => new { addOn.AddOnId, addOn.RestaurantId })
            .HasPrincipalKey(menuAddOn => new { menuAddOn.AddOnId, menuAddOn.RestaurantId })
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(addOn => addOn.UnitPrice).HasPrecision(18, 2);
        builder.ToTable("OrderItemAddOns", table =>
        {
            table.HasCheckConstraint("CK_OrderItemAddOns_Quantity", "\"Quantity\" > 0");
            table.HasCheckConstraint("CK_OrderItemAddOns_Price", "\"UnitPrice\" >= 0");
        });
    }
}
