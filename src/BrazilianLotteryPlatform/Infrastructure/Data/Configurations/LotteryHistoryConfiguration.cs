
using BrazilianLotteryPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;
using System.Text.Json;

namespace BrazilianLotteryPlatform.Infrastructure.Data.Configurations;

/// <summary>
/// Configures the LotteryHistory entity.
/// </summary>
public class LotteryHistoryConfiguration : IEntityTypeConfiguration<LotteryHistory>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<LotteryHistory> builder)
    {
        builder.HasKey(x => new { x.LotteryConfigId, x.Draw });

        builder.Property(x => x.LotteryConfigId)
            .IsRequired();

        builder.Property(x => x.Draw)
            .IsRequired();

        builder.Property(x => x.Numbers)
            .HasConversion(
                numbers => JsonSerializer.Serialize(
                    numbers, JsonSerializerOptions.Default),
                json => JsonSerializer.Deserialize<HashSet<int>>(
                    json, JsonSerializerOptions.Default) ?? new HashSet<int>())
            .IsRequired();

        builder.HasOne<LotteryConfig>()
            .WithMany()
            .HasForeignKey(x => x.LotteryConfigId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
