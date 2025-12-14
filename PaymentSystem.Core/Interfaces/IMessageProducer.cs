namespace PaymentSystem.Core.Interfaces;

// Bu interface (arayüz), bizim RabbitMQ ile konuşma sözleşmemizdir.
// Neden Interface kullanıyoruz?
// Çünkü API katmanı, arka planda RabbitMQ mu var, Kafka mı var, yoksa başka bir şey mi var bilmek zorunda değil.
// Sadece "Mesaj Gönder" metodu olduğunu bilsin yeter. (Dependency Injection için kritik)
public interface IMessageProducer
{
    // generic T: Her türlü nesneyi (PaymentRequest, EmailNotification vb.) gönderebilmek için.
    // queueName: Hangi kuyruğa atacağımızı belirtmek için ("payment_queue" gibi).
    void SendMessage<T>(T message, string queueName);
}
