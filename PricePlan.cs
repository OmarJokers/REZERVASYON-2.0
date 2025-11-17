using System;

namespace REZERVASYON_2._0.Models
{
    public class PricePlan
    {
        public string RoomType { get; set; } = "";  // Standart / Deluxe / Isıtmalı

        // Hafta içi – Hafta sonu
        public int Weekday { get; set; } = 0;       // Hafta içi fiyatı
        public int Weekend { get; set; } = 0;       // Hafta sonu fiyatı
    }
}
