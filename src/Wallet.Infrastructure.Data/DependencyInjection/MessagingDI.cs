using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Infrastructure.Data.DependencyInjection
{
    public static class MessagingDI
    {
        public static IServiceCollection AddMessaging(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            //services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
            //services.AddScoped<IEventPublisher, RabbitMqPublisher>();

            return services;
        }
    }
}
