using FitFind.Domain.Entities.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Support;

public sealed class SupportCategoryConfig : IEntityTypeConfiguration<TbSupportCategory>
{
    public void Configure(EntityTypeBuilder<TbSupportCategory> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(1000);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
    }
}
