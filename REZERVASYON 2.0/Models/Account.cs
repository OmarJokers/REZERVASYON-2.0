using System;

namespace REZERVASYON_2._0.Models
{
    /// "Hesapları Yönet" formu bunu kullanacak.
    public class Account
    {
        public string Title { get; set; } = "";        
        public string Owner { get; set; } = "";        
        public string IBAN { get; set; } = "";         
        public string PaymentMethods { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;   // Oluşturulma tarihi
        public DateTime? ModifiedAt { get; set; } = null;  // Değiştirilme tarihi
    }
}
