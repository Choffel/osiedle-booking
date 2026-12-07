using Business.Domain.Entities;
using Business.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Business.Infrastructure.Persistence.Configurations;

public class WorkingHoursConfiguration : IEntityTypeConfiguration<WorkingHours>
{
    public void Configure(EntityTypeBuilder<WorkingHours> builder)
    {
        builder.ToTable("WorkingHours", table =>
            table.HasCheckConstraint(
                "CK_WorkingHours_Owner",
                "(\"EmployeeId\" IS NOT NULL AND \"BusinessId\" IS NULL) OR (\"EmployeeId\" IS NULL AND \"BusinessId\" IS NOT NULL)"));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => WorkingHoursId.From(value));

        builder.Property(x => x.EmployeeId)
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? EmployeeId.From(value.Value) : null);

        builder.Property(x => x.BusinessId)
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? BusinessId.From(value.Value) : null);

        builder.Property(x => x.Date).IsRequired();
        builder.Property(x => x.StartTime).IsRequired();
        builder.Property(x => x.EndTime).IsRequired();

        builder.HasIndex(x => new { x.EmployeeId, x.Date }).IsUnique();
        builder.HasIndex(x => new { x.BusinessId, x.Date }).IsUnique();
    }
}
