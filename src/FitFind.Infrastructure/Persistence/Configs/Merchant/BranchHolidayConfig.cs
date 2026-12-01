using FitFind.Domain.Enums;
using FitFind.Domain.Entities.Merchant;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Merchant;

public sealed class BranchHolidayConfig : IEntityTypeConfiguration<TbBranchHoliday>
{
    public void Configure(EntityTypeBuilder<TbBranchHoliday> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_BranchHolidays_Type",
                "[HolidayType] IN (N'OneTime',N'Weekly')");
            table.HasCheckConstraint(
                "CK_BranchHolidays_DateOrDay",
                "([HolidayType] = N'OneTime' AND [HolidayDate] IS NOT NULL AND [DayOfWeek] IS NULL) OR " +
                "([HolidayType] = N'Weekly' AND [DayOfWeek] IS NOT NULL AND [HolidayDate] IS NULL)");
            table.HasCheckConstraint(
                "CK_BranchHolidays_DayOfWeek",
                "[DayOfWeek] IS NULL OR [DayOfWeek] IN " +
                "(N'Sunday',N'Monday',N'Tuesday',N'Wednesday',N'Thursday',N'Friday',N'Saturday')");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.Property(e => e.HolidayType)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(BranchHolidayType.OneTime);
        builder.Property(e => e.DayOfWeek)
            .HasConversion<string>()
            .HasMaxLength(10);
        builder.Property(e => e.Name)
            .HasMaxLength(160);
        builder.Property(e => e.Description)
            .HasMaxLength(1000);
        builder.Property(e => e.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(e => e.Branch)
            .WithMany(e => e.Holidays)
            .HasForeignKey(e => e.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(
            e => new { e.BranchId, e.HolidayDate },
            "UQ_BranchHolidays_Branch_Date")
            .IsUnique()
            .HasFilter("[HolidayType] = N'OneTime' AND [HolidayDate] IS NOT NULL AND [IsActive] = 1");
        builder.HasIndex(
            e => new { e.BranchId, e.DayOfWeek },
            "UQ_BranchHolidays_Branch_DayOfWeek")
            .IsUnique()
            .HasFilter("[HolidayType] = N'Weekly' AND [DayOfWeek] IS NOT NULL AND [IsActive] = 1");
        builder.HasIndex(
            e => new { e.BranchId, e.IsActive },
            "IX_BranchHolidays_Branch_Active");
    }
}
