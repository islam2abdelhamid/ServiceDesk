using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceDesk.Api.Entities;

namespace ServiceDesk.Api.Data.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public const int NameMaxLength = 100;

    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Departments");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedOnAdd();

        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(NameMaxLength);

        // Unique among non-deleted departments; a soft-deleted name can be reused.
        builder.HasIndex(d => d.Name)
            .IsUnique()
            .HasFilter("[DeletedAt] IS NULL");

        builder.Property(d => d.Description);

        builder.Property(d => d.IsActive)
            .IsRequired()
            .HasDefaultValue(false);

        // Filled in by SQL Server on insert, never sent by the app.
        builder.Property(d => d.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("SYSDATETIMEOFFSET()")
            .ValueGeneratedOnAdd()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(d => d.UpdatedAt);
        builder.Property(d => d.DeletedAt);
    }
}
