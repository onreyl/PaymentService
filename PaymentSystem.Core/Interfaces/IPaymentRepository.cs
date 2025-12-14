namespace PaymentSystem.Core.Interfaces;

using PaymentSystem.Core.Models;

// Repository Pattern (Depo Deseni):
// Veritabanı işlemlerini soyutlamak için kullanılır.
// Kodun kalanı "Hangi veritabanı var?" (SQL, Oracle, Mongo?) bilmez.
// Sadece "GetAccount" var, "UpdateAccount" var bunu bilir.
public interface IPaymentRepository
{
    // Id'sine göre hesabı getir.
    // Task: Çünkü veritabanına gitmek zaman alır (Asenkron).
    Task<Account> GetAccountByIdAsync(int id);

    // Hesabı güncelle (Bakiye düştükten/arttıktan sonra).
    Task UpdateAccountAsync(Account account);
}
