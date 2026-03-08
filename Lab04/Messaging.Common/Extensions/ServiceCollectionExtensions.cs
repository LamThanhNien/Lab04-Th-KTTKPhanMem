using Microsoft.Extensions.DependencyInjection;
using Messaging.Common.Connection;

namespace Messaging.Common.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRabbitMq(
            this IServiceCollection services,
            string hostName, string userName, string password, string vhost)
        {
            var connectionManager = new ConnectionManager(hostName, userName, password, vhost);
            var connection = connectionManager.GetConnection();
            var channel = connection.CreateModel();

            services.AddSingleton(connectionManager);
            services.AddSingleton(connection);
            services.AddSingleton(channel);

            return services;
        }
    }
}