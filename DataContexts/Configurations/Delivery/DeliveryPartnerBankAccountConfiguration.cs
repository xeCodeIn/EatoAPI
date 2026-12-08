using Eato.Api.DataContexts.DataModels.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Delivery;

public sealed class DeliveryPartnerBankAccountConfiguration : IEntityTypeConfiguration<DeliveryPartnerBankAccount>
{
    public void Configure(EntityTypeBuilder<DeliveryPartnerBankAccount> builder)
    {
        builder.HasOne(account => account.DeliveryPartner)
            .WithMany(partner => partner.BankAccounts)
            .HasForeignKey(account => account.DeliveryPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(account => new { account.DeliveryPartnerId, account.AccountNumber }).IsUnique();
        builder.HasIndex(account => account.DeliveryPartnerId)
            .IsUnique()
            .HasFilter("\"IsPrimary\" = TRUE");
    }
}
