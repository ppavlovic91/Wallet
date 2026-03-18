using System;
using System.Collections.Generic;
using System.Text;
using Wallet.Domain.Data.Abstraction.Entities.Query;

namespace Wallet.Domain.Data.Abstraction.Repositories
{
    public interface IWalletQueries
    {
        Task<WalletQuery?> GetByIdAsync(Guid walletId);
    }
}
