using FitFind.Domain.Entities.Identity;
using FitFind.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Identity;

public sealed class SystemTeamConfig : IEntityTypeConfiguration<TbSystemTeam>
{
    public void Configure(EntityTypeBuilder<TbSystemTeam> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.HasOne<TbUser>()
            .WithOne()
            .HasForeignKey<TbSystemTeam>(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.UserId, "UQ_SystemTeams_UserId")
            .IsUnique();
    }
}
