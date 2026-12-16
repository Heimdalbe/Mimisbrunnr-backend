using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mimisbrunnr.Domain.Verkiezingsmodule;

namespace Mimisbrunnr.Persistence.Configurations.Verkiezingsmodule;

internal class VoterConfiguration : EntityConfiguration<Voter>
{
    public override void Configure(EntityTypeBuilder<Voter> builder)
    {
        base.Configure(builder);
        
        builder.HasOne(v => v.Account)
            .WithMany()
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Volmacht)
            .WithMany()
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}