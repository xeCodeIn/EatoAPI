using Eato.Api.DataContexts.DataModels.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Delivery;

public sealed class DeliveryPartnerStatusHistoryConfiguration : IEntityTypeConfiguration<DeliveryPartnerStatusHistory>
{
    public void Configure(EntityTypeBuilder<DeliveryPartnerStatusHistory> builder)
    {
        builder.HasOne(history => history.DeliveryPartner)
            .WithMany(partner => partner.StatusHistory)
            .HasForeignKey(history => history.DeliveryPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(history => new { history.DeliveryPartnerId, history.ChangedAt });
    }
}
