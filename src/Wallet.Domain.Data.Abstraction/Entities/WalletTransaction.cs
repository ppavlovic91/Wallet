using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Domain.Data.Abstraction.Entities
{
    public sealed class WalletTransaction
    {
        public Guid Id { get; private set; }
        public Guid WalletId { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private WalletTransaction() { }

        public WalletTransaction(Guid walletId, decimal amount)
        {
            Id = Guid.NewGuid();
            WalletId = walletId;
            Amount = amount;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
