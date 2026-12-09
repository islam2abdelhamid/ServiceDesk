using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceDesk.Api.Entities;

namespace ServiceDesk.Api.Data.Configurations;
public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {


        builder.Property(d => d.Name).IsRequired().HasMaxLength(100);

        builder.HasIndex(d => d.Name).IsUnique();

        builder.Property(d => d.Description)
            .IsRequired()
                .HasMaxLength(256);

        builder.HasMany(d => d.Users)
        .WithOne(u => u.Department)
        .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.CreatedAt)
              .IsRequired()
              .HasDefaultValueSql("SYSDATETIMEOFFSET()")
              .ValueGeneratedOnAdd()
              .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
    }
}
