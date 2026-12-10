using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceDesk.Api.Entities;

namespace ServiceDesk.Api.Data.Configurations;
public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.Property(t => t.Title).HasMaxLength(200);
        builder.Property(t => t.Description).HasMaxLength(500);
        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.HasOne(t => t.Requester)
        .WithMany()
        .HasForeignKey(t => t.RequesterId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.CreatedAt)
        .IsRequired()
        .HasDefaultValueSql("SYSDATETIMEOFFSET()")
        .ValueGeneratedOnAdd()
        .Metadata.SetAfterSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);
    }
}