using Messaging.Common.Extensions;
using Messaging.Common.Options;
using Messaging.Common.Publishing;
using Messaging.Common.Topology;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ 1. Bind RabbitMQ config từ appsettings.json
var rabbitMqOptions = builder.Configuration
    .GetSection("RabbitMq")
    .Get<RabbitMqOptions>() ?? new RabbitMqOptions();

// ✅ 2. Đăng ký RabbitMqOptions vào DI (để inject vào Controller)
builder.Services.AddSingleton(rabbitMqOptions);

// ✅ 3. Đăng ký Connection, Channel vào DI
builder.Services.AddRabbitMq(
    hostName: rabbitMqOptions.HostName,
    userName: rabbitMqOptions.UserName,
    password: rabbitMqOptions.Password,
    vhost: rabbitMqOptions.VirtualHost);

// ✅ 4. Đăng ký Publisher vào DI
builder.Services.AddSingleton<Publisher>();

var app = builder.Build();

// ✅ 5. Khởi tạo topology khi app start (tạo Exchange, Queue, Binding)
var channel = app.Services.GetRequiredService<IModel>();
RabbitTopology.EnsureAll(channel, rabbitMqOptions);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();