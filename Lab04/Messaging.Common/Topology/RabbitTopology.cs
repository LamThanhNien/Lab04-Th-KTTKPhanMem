using Messaging.Common.Options;
using RabbitMQ.Client;

namespace Messaging.Common.Topology
{
    public static class RabbitTopology
    {
        public static void EnsureAll(IModel channel, RabbitMqOptions opts)
        {
            // 1. Main exchange (Topic)
            channel.ExchangeDeclare(opts.ExchangeName, ExchangeType.Topic, durable: true, autoDelete: false);

            // 2. Dead Letter Exchange + Queue
            if (!string.IsNullOrWhiteSpace(opts.DlxExchangeName))
            {
                channel.ExchangeDeclare(opts.DlxExchangeName!, ExchangeType.Fanout, durable: true, autoDelete: false);

                if (!string.IsNullOrWhiteSpace(opts.DlxQueueName))
                {
                    channel.QueueDeclare(opts.DlxQueueName!, durable: true, exclusive: false, autoDelete: false);
                    channel.QueueBind(opts.DlxQueueName, opts.DlxExchangeName!, routingKey: "");
                }
            }

            // 3. Business queues với DLX args
            var args = new Dictionary<string, object>();
            if (!string.IsNullOrWhiteSpace(opts.DlxExchangeName))
                args["x-dead-letter-exchange"] = opts.DlxExchangeName;

            channel.QueueDeclare(opts.ProductOrderPlacedQueue, durable: true, exclusive: false, autoDelete: false, arguments: args);
            channel.QueueDeclare(opts.NotificationOrderPlacedQueue, durable: true, exclusive: false, autoDelete: false, arguments: args);

            // 4. Bind queues → exchange với routing key "order.placed"
            channel.QueueBind(opts.ProductOrderPlacedQueue, opts.ExchangeName, "order.placed");
            channel.QueueBind(opts.NotificationOrderPlacedQueue, opts.ExchangeName, "order.placed");
        }
    }
}