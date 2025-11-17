using System;

namespace REZERVASYON_2._0.Models
{
    /// <summary>
    /// Banka / kasa / ödeme hesabı modeli
    /// "Hesapları Yönet" formu bunu kullanacak.
    /// </summary>
    public class Account
    {
        public string Title { get; set; } = "";        // Başlık
        public string Owner { get; set; } = "";        // Hesap Sahibi
        public string Iban { get; set; } = "";         // Hesap Numarası / IBAN
        public string PaymentMethods { get; set; } = "";// Ödeme Yöntemleri

        public DateTime CreatedAt { get; set; } = DateTime.Now;   // Oluşturulma tarihi
        public DateTime? ModifiedAt { get; set; } = DateTime.Now;  // Değiştirilme tarihi
    }
}
