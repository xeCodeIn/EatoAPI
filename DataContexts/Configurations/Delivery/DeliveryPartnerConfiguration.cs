using Eato.Api.DataContexts.DataModels.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Delivery;

public sealed class DeliveryPartnerConfiguration : IEntityTypeConfiguration<DeliveryPartner>
{
    public void Configure(EntityTypeBuilder<DeliveryPartner> builder)
    {
        builder.HasOne(partner => partner.User)
            .WithOne(user => user.DeliveryPartner)
            .HasForeignKey<DeliveryPartner>(partner => partner.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(partner => partner.UserId).IsUnique();
        builder.HasIndex(partner => new { partner.IsActive, partner.IsAvailable, partner.VerificationStatus });
    }
}
