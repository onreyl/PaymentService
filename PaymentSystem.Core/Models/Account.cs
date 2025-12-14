namespace PaymentSystem.Core.Models;

// Bu sınıf bizim veritabanındaki "Hesaplar" tablomuzun karşılığıdır.
// (Entity Framework Core kullanırken bu bir tabloya dönüşecek)
public class Account
{
    // Veritabanındaki Primary Key (Benzersiz anahtar)
    public int Id { get; set; }

    // Hesabın sahibinin adı (Örn: "Ahmet Yılmaz")
    public string OwnerName { get; set; } = string.Empty;

    // Hesaptaki güncel bakiye
    public decimal Balance { get; set; }
}
