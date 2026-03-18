using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Wallet.Domain.Data.Abstraction.Entities.Query;
using Wallet.Domain.Data.Abstraction.Repositories;

namespace Wallet.Infrastructure.Data.Query
{
    internal sealed class WalletQueries : IWalletQueries
    {
        private readonly IDbConnection _connection;

        public WalletQueries(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<WalletQuery?> GetByIdAsync(Guid walletId)
        {
            var sql = @"
            SELECT 
                Id,
                ClientId,
                Balance
            FROM Wallets
            WHERE Id = @WalletId";

            return await _connection.QueryFirstOrDefaultAsync<WalletQuery>(
                sql,
                new { WalletId = walletId }
            );
        }
    }
}
