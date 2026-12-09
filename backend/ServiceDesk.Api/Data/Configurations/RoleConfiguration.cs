using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceDesk.Api.Entities;

namespace ServiceDesk.Api.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {

        builder.Property(r => r.Name).IsRequired()
        .HasMaxLength(100);

        builder.Property(r => r.Description)
            .IsRequired()
                .HasMaxLength(256);

        builder.HasIndex(r => r.Name)
        .IsUnique();

        builder.HasMany(r => r.Users)
        .WithOne(u => u.Role)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Permissions)
        .WithOne(p => p.Role)
        .OnDelete(DeleteBehavior.Cascade);

        builder.Property(d => d.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("SYSDATETIMEOFFSET()")
            .ValueGeneratedOnAdd()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
    }
}