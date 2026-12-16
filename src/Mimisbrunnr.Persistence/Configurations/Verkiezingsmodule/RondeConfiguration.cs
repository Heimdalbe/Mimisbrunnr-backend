using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mimisbrunnr.Domain.Verkiezingsmodule;

namespace Mimisbrunnr.Persistence.Configurations.Verkiezingsmodule;

internal class RondeConfiguration : EntityConfiguration<Ronde>
{
    public override void Configure(EntityTypeBuilder<Ronde> builder)
    {
        base.Configure(builder);
        
        builder.Property(r => r.Name).HasMaxLength(200).IsRequired();
        builder.HasMany(r => r.VerkiesbareFuncties).WithOne().OnDelete(DeleteBehavior.Cascade);
    }
}