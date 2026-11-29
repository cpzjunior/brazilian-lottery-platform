
using BrazilianLotteryPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrazilianLotteryPlatform.Infrastructure.Data.Configurations;

/// <summary>
/// Configures the LotteryConfig entity.
/// </summary>
public class LotteryConfigConfiguration : IEntityTypeConfiguration<LotteryConfig>
{
    /// <summary>
    /// Configures the LotteryConfig entity model.
    /// </summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Configure(EntityTypeBuilder<LotteryConfig> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired();
    }
}
