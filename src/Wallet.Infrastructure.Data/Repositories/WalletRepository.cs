using System;
using System.Collections.Generic;
using System.Text;
using Wallet.Domain.Data.Abstraction.Repositories;
using Wallet.Infrastructure.Data.DbContext;

namespace Wallet.Infrastructure.Data.Repositories
{
    internal sealed class WalletRepository : IWalletRepository
    {
        private readonly AppDbContext _context;

        public WalletRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Domain.Data.Abstraction.Entities.Wallet wallet)
        {
            await _context.Wallets.AddAsync(wallet);
        }
    }
}
