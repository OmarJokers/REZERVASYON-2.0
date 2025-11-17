using System;
using System.Collections.Generic;
using YourNamespaceHere.Models;

namespace REZERVASYON_2._0.Services
{
    public static class AppData
    {
        // Uygulama boyunca kullanılan ana listeler
        public static List<Account> Accounts { get; private set; } = new();
        public static List<PriceList> PriceLists { get; private set; } = new();
        public static List<Note> Notes { get; private set; } = new();

        // JSON dosya isimleri
        private const string AccountsFile = "accounts.json";
        private const string PricesFile = "prices.json";
        private const string NotesFile = "notes.json";

        /// <summary>
        /// Program başlarken çağıracağız.
        /// JSON varsa ordan yükler, yoksa demo data ile başlatır.
        /// </summary>
        public static void LoadAll()
        {
            // 1) Hesaplar
            var defaultAccounts = new List<Account>
            {
                new Account
                {
                    Title = "Kasa",
                    Owner = "Resepsiyon",
                    IbanOrNumber = "Yok",
                    PaymentMethods = "Nakit, Kredi Kartı"
                },
                new Account
                {
                    Title = "Banka Hesabı",
                    Owner = "Şirket",
                    IbanOrNumber = "TR00 0000 0000 0000 0000 0000 00",
                    PaymentMethods = "Havale, EFT"
                }
            };
            Accounts = JsonStore.Load(AccountsFile, defaultAccounts);

            // 2) Fiyat listeleri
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

            // 3) Notlar
            var defaultNotes = new List<Note>(); // boş başlayabilir
            Notes = JsonStore.Load(NotesFile, defaultNotes);
        }

        // Tek tek kaydetme fonksiyonları
        public static void SaveAccounts() => JsonStore.Save(AccountsFile, Accounts);
        public static void SavePrices() => JsonStore.Save(PricesFile, PriceLists);
        public static void SaveNotes() => JsonStore.Save(NotesFile, Notes);
    }
}
