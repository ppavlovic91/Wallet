using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;
using Wallet.Domain.Data.Abstraction.Entities;

namespace Wallet.Infrastructure.Data.DbContext
{
    internal sealed class AppDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbSet<Wallet.Domain.Data.Abstraction.Entities.Wallet> Wallets => Set<Wallet.Domain.Data.Abstraction.Entities.Wallet>();
        public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();
        public DbSet<Campaign> Campaigns => Set<Campaign>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            AddOutboxMessages();

            return await base.SaveChangesAsync(ct);
        }

        private void AddOutboxMessages()
        {
            var domainEvents = ChangeTracker
                .Entries()
                .SelectMany(e =>
                {
                    var eventsProperty = e.Entity.GetType().GetProperty("Events");
                    return eventsProperty?.GetValue(e.Entity) as IEnumerable<object>
                           ?? Enumerable.Empty<object>();
                })
                .ToList();

            foreach (var @event in domainEvents)
            {
                OutboxMessages.Add(new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    Type = @event.GetType().Name,
                    Payload = System.Text.Json.JsonSerializer.Serialize(@event),
                    OccurredOn = DateTime.UtcNow
                });
            }
        }
    }
}
