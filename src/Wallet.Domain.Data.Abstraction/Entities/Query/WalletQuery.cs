using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Domain.Data.Abstraction.Entities.Query
{
    public sealed class WalletQuery
    {
        public Guid Id { get; set; }
        public Guid ClientId { get; set; }
        public decimal Balance { get; set; }
    }
}
