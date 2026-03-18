using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Domain.Data.Abstraction.Repositories
{
    public interface IWalletRepository
    {
        Task AddAsync(Wallet.Domain.Data.Abstraction.Entities.Wallet wallet);
    }
}
