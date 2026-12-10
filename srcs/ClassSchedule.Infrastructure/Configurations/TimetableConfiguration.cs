using ClassSchedule.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassSchedule.Infrastructure.Configurations;

/// <summary>
/// <see cref="Timetable"/> 的实体配置
/// </summary>
internal sealed class TimetableConfiguration : IEntityTypeConfiguration<Timetable>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Timetable> builder)
    {
        _ = builder.HasKey(static t => t.Id);
        _ = builder.Property(static t => t.Id).ValueGeneratedNever();
        _ = builder.OwnsMany(static t => t.PeriodDefinitions, PeriodDefinitionConfiguration.Configure);
        _ = builder.OwnsMany(static t => t.Courses, CourseConfiguration.Configure);
    }
}
