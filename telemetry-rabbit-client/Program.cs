using System.Text;
using RabbitMQ.Client;

Console.WriteLine("Noise Sensor iniciado");


var conFactory = new ConnectionFactory{ HostName = "localhost", Port = 5672, UserName ="admin", Password="admin123" };
using var connection = await conFactory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();
await channel.QueueDeclareAsync(queue: "telemetry",
                                    durable: false,
                                    exclusive: false,
                                    autoDelete: false);
while (true)
{

    Console.WriteLine("Por favor ingrese los decibeles para enviarlos desde el dispositivo a la cola");
    string? decibels = Console.ReadLine();
    if (!String.IsNullOrWhiteSpace(decibels))
    {
        var body = Encoding.UTF8.GetBytes(decibels);
        await channel.BasicPublishAsync(exchange: string.Empty, routingKey: "telemetry", body: body);
        Console.WriteLine("[x] Enviado {0}", decibels);
    }
}

