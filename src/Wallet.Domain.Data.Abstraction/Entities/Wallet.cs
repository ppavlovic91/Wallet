using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Domain.Data.Abstraction.Entities
{
    public sealed class Wallet
    {
        public Guid Id { get; private set; }
        public Guid ClientId { get; private set; }
        public decimal Balance { get; private set; }
        public int Status { get; private set; }

        private readonly List<WalletTransaction> _transactions = new();
        public IReadOnlyCollection<WalletTransaction> Transactions => _transactions;

        private Wallet() { }

        public Wallet(Guid clientId)
        {
            Id = Guid.NewGuid();
            ClientId = clientId;
            Balance = 0;
            Status = 1;
        }

        public void AddTransaction(decimal amount)
        {
            Balance += amount;
            _transactions.Add(new WalletTransaction(Id, amount));
        }
    }
}
