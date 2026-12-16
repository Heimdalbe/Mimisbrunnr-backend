using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mimisbrunnr.Domain.Verkiezingsmodule;

namespace Mimisbrunnr.Persistence.Configurations.Verkiezingsmodule;

internal class KandidaatConfiguration : EntityConfiguration<Kandidaat>
{
    public override void Configure(EntityTypeBuilder<Kandidaat> builder)
    {
        base.Configure(builder);
        
        builder.Property(k => k.Name).HasMaxLength(200).IsRequired();
    }
}