using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Wallet.Domain.Data.Abstraction.Repositories;
using Wallet.Infrastructure.Data.Query;

namespace Wallet.Infrastructure.Data.DependencyInjection
{
    public static class QueriesDI
    {
        public static IServiceCollection AddQueries(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddScoped<IDbConnection>(sp =>
                new SqlConnection(configuration.GetConnectionString("Default")));

            services.AddScoped<IWalletQueries, WalletQueries>();

            return services;
        }
    }
}
