using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Wallet.Domain.Data.Abstraction.Entities;

namespace Wallet.Infrastructure.Data.Configurations
{
    internal sealed class WalletConfiguration : IEntityTypeConfiguration<Wallet.Domain.Data.Abstraction.Entities.Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet.Domain.Data.Abstraction.Entities.Wallet> builder)
        {
            builder.ToTable("Wallets");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ClientId)
                .IsRequired();

            builder.Property(x => x.Balance)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(x => x.Status)
                .IsRequired();

            builder.HasMany(x => x.Transactions)
                .WithOne()
                .HasForeignKey(x => x.WalletId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.ClientId);

            builder.Property<DateTime>("CreatedAt")
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
