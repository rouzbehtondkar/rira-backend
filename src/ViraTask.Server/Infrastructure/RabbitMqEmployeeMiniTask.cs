using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ViraTask.Server.Infrastructure;

// این تمرین مثل یک صندوق پیام است: بخش فرستنده پیام را داخل صندوق می‌گذارد
// و بخش گیرنده هر وقت آماده شد، پیام را از صندوق برمی‌دارد و پردازش می‌کند.
public sealed class RabbitMqEmployeeMiniTask
{
    // نام صندوقی که پیام‌های ایجاد کارمند در آن نگهداری می‌شوند.
    private const string QueueName = "employee-created";

    // آدرس محل قرار گرفتن صندوق پیام را از تنظیمات می‌گیریم.
    private readonly ConnectionFactory _connectionFactory;

    public RabbitMqEmployeeMiniTask(string hostName = "localhost")
    {
        // برای این تمرین، صندوق پیام روی همین دستگاه در نظر گرفته شده است.
        _connectionFactory = new ConnectionFactory
        {
            HostName = hostName
        };
    }

    // تمرین بخش اول: پیام ایجاد کارمند را به صندوق می‌فرستیم.
    public void PublishEmployeeCreated(Guid employeeId, string employeeName)
    {
        // ارتباط با صندوق پیام را باز می‌کنیم.
        using var connection = _connectionFactory.CreateConnection();

        // یک مسیر ارتباطی برای فرستادن پیام می‌سازیم.
        using var channel = connection.CreateModel();

        // اگر صندوق هنوز ساخته نشده باشد، آن را ایجاد می‌کنیم.
        channel.QueueDeclare(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        // اطلاعات کارمند را به شکل متن قابل انتقال درمی‌آوریم.
        var message = new EmployeeCreatedMessage(
            employeeId,
            employeeName,
            DateTime.UtcNow);

        var messageJson = JsonSerializer.Serialize(message);

        // متن پیام را به داده‌ی قابل ارسال تبدیل می‌کنیم.
        var messageBody = Encoding.UTF8.GetBytes(messageJson);

        // پیام را به صندوق می‌فرستیم تا گیرنده بعداً آن را بردارد.
        channel.BasicPublish(
            exchange: "",
            routingKey: QueueName,
            basicProperties: null,
            body: messageBody);
    }

    // تمرین بخش دوم: پیام‌ها را از صندوق می‌خوانیم و پردازش می‌کنیم.
    public RabbitMqConsumerSession StartConsuming(Action<EmployeeCreatedMessage> handleMessage)
    {
        // ارتباط با صندوق پیام را باز می‌کنیم.
        var connection = _connectionFactory.CreateConnection();

        // یک مسیر ارتباطی برای دریافت پیام می‌سازیم.
        var channel = connection.CreateModel();

        // همان صندوق فرستنده را آماده می‌کنیم تا اگر وجود نداشت ساخته شود.
        channel.QueueDeclare(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        // در هر نوبت فقط یک پیام می‌گیریم تا قبل از پیام بعدی فرصت پردازش داشته باشیم.
        channel.BasicQos(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false);

        // این بخش به ما خبر می‌دهد که پیام تازه‌ای به دستمان رسیده است.
        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += (_, eventArgs) =>
        {
            try
            {
                // داده‌ی دریافتی را دوباره به متن تبدیل می‌کنیم.
                var messageJson = Encoding.UTF8.GetString(eventArgs.Body.ToArray());

                // متن را به اطلاعات کارمند تبدیل می‌کنیم.
                var message = JsonSerializer.Deserialize<EmployeeCreatedMessage>(messageJson);

                if (message is null)
                {
                    // پیام قابل فهم نیست؛ آن را تأیید نمی‌کنیم تا از دست نرود.
                    return;
                }

                // کار اصلی پیام را به تابعی می‌سپاریم که هنگام شروع دریافت داده‌ایم.
                handleMessage(message);

                // فقط پس از موفقیت پردازش، به صندوق می‌گوییم پیام انجام شد.
                channel.BasicAck(eventArgs.DeliveryTag, multiple: false);
            }
            catch
            {
                // در این تمرین پیام ناموفق دوباره به صندوق برگردانده می‌شود.
                channel.BasicNack(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: true);
            }
        };

        // دریافت پیام‌ها را آغاز می‌کنیم؛ این کار تا زمان بستن نشست ادامه دارد.
        channel.BasicConsume(
            queue: QueueName,
            autoAck: false,
            consumer: consumer);

        // ارتباط‌ها را نگه می‌داریم تا فراخواننده بتواند بعداً آن‌ها را ببندد.
        return new RabbitMqConsumerSession(connection, channel);
    }
}

// شکل اطلاعاتی که فرستنده داخل پیام قرار می‌دهد.
public sealed record EmployeeCreatedMessage(
    Guid EmployeeId,
    string EmployeeName,
    DateTime CreatedAtUtc);

// این نشست، ارتباط دریافت پیام را باز نگه می‌دارد و هنگام پایان آن را می‌بندد.
public sealed class RabbitMqConsumerSession(
    IConnection connection,
    IModel channel) : IDisposable
{
    public void Dispose()
    {
        // ابتدا مسیر ارتباطی را می‌بندیم.
        channel.Dispose();

        // سپس ارتباط اصلی با صندوق پیام را می‌بندیم.
        connection.Dispose();
    }
}
