using CorporateTranslator.Api.Models.Auth;
using CorporateTranslator.Api.Models.Telemetry;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CorporateTranslator.Api.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<UsageEvent> UsageEvents => Set<UsageEvent>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.DisplayName)
                .HasMaxLength(100)
                .IsRequired();
        });

        builder.Entity<UsageEvent>(entity =>
        {
            entity.Property(usageEvent => usageEvent.IpAddress)
                .HasMaxLength(64);

            entity.Property(usageEvent => usageEvent.Endpoint)
                .HasMaxLength(64)
                .IsRequired();

            entity.Property(usageEvent => usageEvent.PromptKey)
                .HasMaxLength(64);

            entity.Property(usageEvent => usageEvent.Client)
                .HasMaxLength(64);

            entity.Property(usageEvent => usageEvent.ErrorCategory)
                .HasMaxLength(128);

            entity.Property(usageEvent => usageEvent.OpenAiModel)
                .HasMaxLength(128);

            entity.Property(usageEvent => usageEvent.OpenAiAudioModel)
                .HasMaxLength(128);

            entity.HasIndex(usageEvent => usageEvent.OccurredAtUtc);
            entity.HasIndex(usageEvent => usageEvent.UserId);
            entity.HasIndex(usageEvent => usageEvent.Endpoint);
            entity.HasIndex(usageEvent => usageEvent.PromptKey);
            entity.HasIndex(usageEvent => usageEvent.Client);
            entity.HasIndex(usageEvent => usageEvent.ErrorCategory);
        });
    }
}
