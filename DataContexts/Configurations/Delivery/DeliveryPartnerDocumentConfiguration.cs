using Eato.Api.DataContexts.DataModels.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Delivery;

public sealed class DeliveryPartnerDocumentConfiguration : IEntityTypeConfiguration<DeliveryPartnerDocument>
{
    public void Configure(EntityTypeBuilder<DeliveryPartnerDocument> builder)
    {
        builder.HasOne(document => document.DeliveryPartner)
            .WithMany(partner => partner.Documents)
            .HasForeignKey(document => document.DeliveryPartnerId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(document => document.FileAttachment)
            .WithMany()
            .HasForeignKey(document => document.FileAttachmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(document => document.Status).HasColumnName("VerificationStatus");
        builder.HasIndex(document => new { document.DeliveryPartnerId, document.Status, document.CreatedAt });
    }
}
