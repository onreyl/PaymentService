namespace PaymentSystem.Core.Models;

// Bu sınıf, sistemimizdeki en temel veri yapısıdır.
// Hem API'nin müşteriden aldığı datayı,
// Hem de RabbitMQ kuyruğunda taşınacak mesajı temsil eder.
public class PaymentRequest
{
    // Her transferin dünyada benzersiz (Unique) bir kimliği olmalı.
    // Guid.NewGuid() ile rastgele eşsiz bir ID oluşturuyoruz.
    public Guid Id { get; set; } = Guid.NewGuid();

    // Parayı gönderen kişinin hesap ID'si (Veritabanındaki ID)
    public int FromAccountId { get; set; }

    // Parayı alacak olan kişinin hesap ID'si
    public int ToAccountId { get; set; }

    // Gönderilecek para miktarı
    public decimal Amount { get; set; }

    // İşlemin ne zaman oluşturulduğu. 
    // UtcNow kullanıyoruz çünkü sunucular farklı saat dilimlerinde olabilir.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
