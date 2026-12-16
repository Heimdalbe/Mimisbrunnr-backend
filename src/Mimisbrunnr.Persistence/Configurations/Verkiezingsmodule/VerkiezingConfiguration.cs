using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mimisbrunnr.Domain.Verkiezingsmodule;

namespace Mimisbrunnr.Persistence.Configurations.Verkiezingsmodule;

internal class VerkiezingConfiguration : EntityConfiguration<Verkiezing>
{
    public override void Configure(EntityTypeBuilder<Verkiezing> builder)
    {
        base.Configure(builder);
        
        builder.Property(v => v.Name).HasMaxLength(200).IsRequired();
        builder.Property(v => v.Date).HasDefaultValue(DateOnly.FromDateTime(DateTime.UtcNow));
        builder.HasMany(v => v.Rondes).WithOne().OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(v => v.Voters).WithOne().OnDelete(DeleteBehavior.Cascade);
    }
}