using REZERVASYON_2._0.Models;
using System;
using System.Collections.Generic;

namespace REZERVASYON_2._0.Services
{
    public static class AppData
    {
        public static List<Account> Accounts { get; private set; } = new();
        public static List<PriceList> PriceLists { get; private set; } = new();


        private const string AccountsFile = "accounts.json";
        private const string PricesFile = "prices.json";

        public static void LoadAll()
        {
            var demoAccount = new List<Account>
            {
                new Account
                {
                    Title = "Banka Hesabı",
                    Owner = "Şirket",
                    IBAN = "TR00 0000 0000 0000 0000 0000 00",
                    PaymentMethods = "Havale, EFT",
                    CreatedAt  = new DateTime(2025, 5, 1),
                    ModifiedAt = null
                }
            };
            Accounts = JsonStore.Load(AccountsFile, demoAccount);

            var demoPriceList = new PriceList
            {
                Title = "Temmuz 09-31",
                CreatedAt = DateTime.Now,
                CheckIn = new DateTime(DateTime.Today.Year, 7, 9),
                CheckOut = new DateTime(DateTime.Today.Year, 7, 31),
                Items = new Dictionary<string, PricePlan>
                {
                    ["Standart"] = new PricePlan { Weekday = 3000, Weekend = 4000 },
                    ["Deluxe"] = new PricePlan { Weekday = 4500, Weekend = 5500 }
                }
            };

            PriceLists = JsonStore.Load(PricesFile, new List<PriceList> { demoPriceList });


        }

        // Tek tek kaydetme fonksiyonları
        public static void SaveAccounts() => JsonStore.Save(AccountsFile, Accounts);
        public static void SavePrices() => JsonStore.Save(PricesFile, PriceLists);
    }
}
