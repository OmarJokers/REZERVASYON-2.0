using REZERVASYON_2._0.Models;
using REZERVASYON_2._0.Services;
using System;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace REZERVASYON_2._0
{
    public partial class FrmGetQuote : Form
    {
        public FrmGetQuote()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;

            dtpIn.Format = dtpOut.Format = DateTimePickerFormat.Custom;
            dtpIn.CustomFormat = dtpOut.CustomFormat = "dd.MM.yyyy";

            dtpIn.Value = DateTime.Today;
            dtpOut.Value = DateTime.Today.AddDays(1);

            txtTotal.ReadOnly = true;

            LoadRoomTypes();

            // fiyatı otomatik hesaplıyom
            dtpIn.ValueChanged += (_, __) => UpdatePrice();
            dtpOut.ValueChanged += (_, __) => UpdatePrice();
            cboRoomType.SelectedIndexChanged += (_, __) => UpdatePrice();
            numAdults.ValueChanged += (_, __) => UpdatePrice();
            btnCalculate.Click += (_, __) => CopyPriceMessage();
        }

        private void LoadRoomTypes()
        {
            var roomTypes = AppData.PriceLists
                .SelectMany(pl => pl.Items.Keys)
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(x => x)
                .ToList();

            cboRoomType.Items.Clear();
            cboRoomType.Items.AddRange(roomTypes.Cast<object>().ToArray());

            if (cboRoomType.Items.Count > 0)
                cboRoomType.SelectedIndex = 0;
        }
        //  OTOMATİK FİYAT HESAPLAMA
        private void UpdatePrice()//oda tipi, giriş çıkış tarihleri, yetişkin sayısını alıp toplam fiyatı hesaplıyom
        {
            if (cboRoomType.SelectedItem is null)
            {
                txtTotal.Text = "0₺";
                return;
            }

            var roomType = cboRoomType.SelectedItem.ToString()!;
            var checkIn = dtpIn.Value.Date;
            var checkOut = dtpOut.Value.Date;

            if (checkOut <= checkIn)
            {
                txtTotal.Text = "0₺";
                return;
            }

            int nights = (checkOut - checkIn).Days;
            int adults = (int)numAdults.Value;

            var plist = AppData.PriceLists
                .FirstOrDefault(pl => checkIn >= pl.CheckIn && checkOut <= pl.CheckOut);

            int total = 0;

            if (plist != null && plist.Items.TryGetValue(roomType, out var plan))
            {
                // Hafta içi / sonu
                for (var dt = checkIn; dt < checkOut; dt = dt.AddDays(1))
                {
                    bool weekend = (dt.DayOfWeek == DayOfWeek.Friday ||
                                    dt.DayOfWeek == DayOfWeek.Saturday);

                    total += weekend ? plan.Weekend : plan.Weekday;
                }
            }

            // EXTRA KİŞİ ÜCRETİ
            int extraPeople = Math.Max(0, adults - 2);
            total += extraPeople * 500;

            txtTotal.Text = total.ToString("N0") + "₺";
        }
        //  MESAJ KOPYALAMA (BUTON)
        private void CopyPriceMessage()
        {
            var checkIn = dtpIn.Value.Date;
            var checkOut = dtpOut.Value.Date;

            // Bu tarih aralığına uygun fiyat listesini bul
            var priceList = AppData.PriceLists
                .FirstOrDefault(pl => checkIn >= pl.CheckIn && checkOut <= pl.CheckOut);

            var sb = new StringBuilder();

            sb.AppendLine("Merhabalar bungalovlarımız oda&kahvaltı olarak fiyatlandırılmaktadır");
            sb.AppendLine();

            // Eğer fiyat listesi bulunduysa tüm oda tiplerini yaz
            if (priceList != null)
            {
                sb.AppendLine($"*{priceList.Title} tarihli fiyat listesi:*");
                sb.AppendLine();

                foreach (var kv in priceList.Items)
                {
                    string room = kv.Key;
                    var plan = kv.Value;

                    sb.AppendLine($"• {room} oda");
                    sb.AppendLine($"  Hafta içi : {plan.Weekday:N0}₺");
                    sb.AppendLine($"  Hafta sonu: {plan.Weekend:N0}₺");
                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine("*Seçtiğiniz tarih aralığı için fiyat listesi bulunamadı.*");
                sb.AppendLine();
            }

            // Sabit mesajlar
            sb.AppendLine("*Cumartesi minimum 2 gece konaklama hizmeti sağlanmaktadır.");
            sb.AppendLine("*0-6 yaş arası ücretsizdir.");
            sb.AppendLine("*Extra kişi başı ücret 500₺’dir.");
            sb.AppendLine("Check in: 14:00  Check out: 11:00");

            Clipboard.SetText(sb.ToString());
            MessageBox.Show("Fiyat mesajı kopyalandı!");
        }

    }
}
