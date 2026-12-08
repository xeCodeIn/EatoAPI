using Eato.Api.DataContexts.DataModels.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eato.Api.DataContexts.Configurations.Order;

public sealed class OrderNoteConfiguration : IEntityTypeConfiguration<OrderNote>
{
    public void Configure(EntityTypeBuilder<OrderNote> builder)
    {
        builder.HasOne(note => note.Order)
            .WithMany()
            .HasForeignKey(note => note.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(note => new { note.OrderId, note.CreatedAt });
    }
}
