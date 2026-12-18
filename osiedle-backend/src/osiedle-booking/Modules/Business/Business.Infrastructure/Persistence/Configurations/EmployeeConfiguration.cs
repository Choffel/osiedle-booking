using Business.Domain.Aggregates;
using Business.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using osiedle_booking.BuildingBlocks.ValueObjects;

namespace Business.Infrastructure.Persistence.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasConversion(
                id => id.Value,
                value => EmployeeId.From(value));
        
        builder.Property(e => e.BusinessId)
            .HasConversion(
                id => id != null ? id.Value : (Guid?)null,
                value => value.HasValue ? BusinessId.From(value.Value) : null);

        builder.Property(e => e.UserId)
            .HasConversion(
                id => id != null ? id.Value : (Guid?)null,
                value => value.HasValue ? UserId.From(value.Value) : null);
        
        builder.Property(e => e.FirstName)
            .HasMaxLength(50) 
            .IsRequired();
        
        builder.Property(e => e.LastName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.Position)
            .HasMaxLength(100)
            .IsRequired();
        
        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(e => e.Email).IsUnique();

        builder.Property(e => e.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

            //TODO: избавиться от этого куска говна
        builder.Ignore(e => e.WorkDaySchedule);
        var workDaySchedulesConverter = new ValueConverter<IReadOnlyCollection<WorkDaySchedule>, string>(
            schedules => JsonSerializer.Serialize(schedules),
            json => JsonSerializer.Deserialize<List<WorkDaySchedule>>(json) ?? new List<WorkDaySchedule>());
        var workDaySchedulesComparer = new ValueComparer<IReadOnlyCollection<WorkDaySchedule>>(
            (left, right) => left!.SequenceEqual(right!),
            schedules => schedules.Aggregate(0, (hash, schedule) => HashCode.Combine(hash, schedule)),
            schedules => (IReadOnlyCollection<WorkDaySchedule>)schedules.ToList());
        var schedulesProperty = builder.Property(e => e.WorkDaySchedules)
            .HasConversion(workDaySchedulesConverter);
        schedulesProperty.Metadata.SetValueComparer(workDaySchedulesComparer);
        schedulesProperty.Metadata.SetField("_workDaySchedules");
        schedulesProperty.UsePropertyAccessMode(PropertyAccessMode.Field);

        
        builder.HasQueryFilter(e => e.DeletedAt == null);

        
        builder.HasMany(e => e.BookableServices)
            .WithOne() 
            .HasForeignKey(s => s.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade); 
        
        builder.Navigation(e => e.BookableServices)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}