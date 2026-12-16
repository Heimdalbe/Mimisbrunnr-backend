using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mimisbrunnr.Domain.Verkiezingsmodule;

namespace Mimisbrunnr.Persistence.Configurations.Verkiezingsmodule;

internal class VerkiesbareFunctieConfiguration : EntityConfiguration<VerkiesbareFunctie>
{
    public override void Configure(EntityTypeBuilder<VerkiesbareFunctie> builder)
    {
        base.Configure(builder);
        
        builder.Property(v => v.Name).HasMaxLength(200).IsRequired();
        builder.HasMany(v => v.Kandidaten).WithOne().OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(f => f.Gestemd).WithOne().OnDelete(DeleteBehavior.Cascade);
    }
}