using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceDesk.Api.Entities;

namespace ServiceDesk.Api.Data.Configurations;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.Email).IsRequired()
        .HasMaxLength(256);

        builder.Property(u => u.FirstName).IsRequired()
        .HasMaxLength(100);
        builder.Property(u => u.LastName).IsRequired()
       .HasMaxLength(100);

        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(d => d.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("SYSDATETIMEOFFSET()")
            .ValueGeneratedOnAdd()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
    }
}