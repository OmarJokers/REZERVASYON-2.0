using System;
using System.Collections.Generic;

namespace REZERVASYON_2._0.Models
{
    /// <summary>
    /// "Temmuz 09-31", "Bayram Tarifesi" gibi bir fiyat listesi.
    /// Üst düğüm: PriceList, alt düğümler: oda tipi + fiyat (PricePlan)
    /// </summary>
    public class PriceList
    {
        public string Title { get; set; } = "";          // "1 Ekim 1 Kasım" / "Yeni Fiyat Listesi"

        public DateTime CreatedAt { get; set; } = DateTime.Now;   // Oluşturulma
        public DateTime ModifiedAt { get; set; } = DateTime.Now;  // Değiştirilme

        public DateTime CheckIn { get; set; } = DateTime.Today;
        public DateTime CheckOut { get; set; } = DateTime.Today.AddDays(1);

        // Oda tipi bazlı fiyatlar
        // Key = "Standart", "Deluxe", "Isıtmalı"
        public Dictionary<string, PricePlan> Items { get; set; } = new();
    }
}
