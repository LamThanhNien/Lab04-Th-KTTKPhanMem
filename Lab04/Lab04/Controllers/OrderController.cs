using Messaging.Common.Events;
using Messaging.Common.Options;
using Messaging.Common.Publishing;
using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly Publisher _publisher;
        private readonly RabbitMqOptions _options;

        public OrderController(Publisher publisher, RabbitMqOptions options)
        {
            _publisher = publisher;
            _options = options;
        }

        [HttpPost("place")]
        public IActionResult PlaceOrder([FromBody] PlaceOrderRequest request)
        {
            // Tạo event
            var orderEvent = new OrderPlacedEvent
            {
                OrderId = Guid.NewGuid(),
                UserId = request.UserId,
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}",
                CustomerName = request.CustomerName,
                CustomerEmail = request.CustomerEmail,
                PhoneNumber = request.PhoneNumber,
                TotalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice),
                Items = request.Items.Select(i => new OrderItemLine
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            // Publish lên RabbitMQ
            _publisher.Publish(
                exchange: _options.ExchangeName,
                routingKey: "order.placed",
                message: orderEvent,
                correlationId: orderEvent.CorrelationId);

            return Ok(new
            {
                Message = "Order placed successfully!",
                OrderId = orderEvent.OrderId,
                OrderNumber = orderEvent.OrderNumber,
                TotalAmount = orderEvent.TotalAmount
            });
        }
    }

    // Request DTO
    public class PlaceOrderRequest
    {
        public Guid UserId { get; set; }
        public string CustomerName { get; set; } = null!;
        public string CustomerEmail { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public List<OrderItemRequest> Items { get; set; } = new();
    }

    public class OrderItemRequest
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}