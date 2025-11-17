using System;
using System.Collections.Generic;

namespace REZERVASYON_2._0.Models
{
    public class PriceList
    {
        public string Title { get; set; } = "";          

        public DateTime CreatedAt { get; set; } = DateTime.Now;  
        public DateTime ModifiedAt { get; set; } = DateTime.Now;  

        public DateTime CheckIn { get; set; } = DateTime.Today;
        public DateTime CheckOut { get; set; } = DateTime.Today.AddDays(1);

        public Dictionary<string, PricePlan> Items { get; set; } = new();
    }
}
