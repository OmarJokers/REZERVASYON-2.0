using REZERVASYON_2._0.Models;
using REZERVASYON_2._0.Services;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace REZERVASYON_2._0
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            AppData.LoadAll();
            // 2 butona dusurdum rezervasyon yapa gerek yok
            txtTotal.TextChanged += (_, __) => CalculateDue();
            txtDeposit.TextChanged += (_, __) => CalculateDue();

            // BUTON OLAYLARI

            btnCopyCustomer.Click +=  btnCopyCustomer_Click;
            btnCopyFrontdesk.Click += btnCopyFrontdesk_Click;

            // Rezervasyon sorumluları
            cboEmployee.Items.AddRange(new[] { "Ömer", "Muhammed", "Ahmet", "ALİMERTÇETİN" });
            if (cboEmployee.Items.Count > 0)
                cboEmployee.SelectedIndex = 0;
            // Oda tipleri
            cboRoomType.Items.AddRange(new[] { "Standart", "Deluxe", "Isıtmalı" });
            if (cboRoomType.Items.Count > 0)
                cboRoomType.SelectedIndex = 0;
            // Hesapları yükle
            cboAccount.DataSource = AppData.Accounts;
            cboAccount.DisplayMember = "Title";

            mnuManageAccounts.Click += (_, __) =>
            {
                var frm = new FrmAccounts();
                frm.ShowDialog();
            };

            mnuManagePrices.Click += (_, __) =>
            {
                var frm = new FrmPrices();
                frm.ShowDialog();
            };

            mnuGetQuote.Click += (_, __) =>
            {
                using (var frm = new FrmGetQuote())
                {
                    frm.ShowDialog(this);
                }
            };

        }
        private void CalculateDue()
        {
            if (decimal.TryParse(txtTotal.Text, out var total) &&
                decimal.TryParse(txtDeposit.Text, out var deposit))
            {
                txtDue.Text = (total - deposit).ToString();
            }
            else
            {
                txtDue.Text = ""; // Geçersiz giriş durumunda boş bırak
            }
        }
        private void btnCopyCustomer_Click(object sender, EventArgs e)
        {
            string msg =
        $@"MERHABALAR
HERHANGİ BİR KARIŞIKLIK OLMAMASI İÇİN STANDART VE DELUXE ODA OLARAK İKİ FARKLI ODA SEÇENEĞİMİZ OLDUĞUNU TEKRAR HATIRLATMAK İSTERİZ.
PYRAMID SAPANCA
ODA TİPİ: {cboRoomType.Text}
İSİM SOYİSİM: {txtFirstName.Text} {txtLastName.Text}
TEL NO: {txtPhone.Text}
GİRİŞ: {dtpCheckIn.Value:dd.MM.yyyy}
ÇIKIŞ: {dtpCheckOut.Value:dd.MM.yyyy}
KİŞİ SAYISI: {numAdult.Value}Y
TOPLAM ÜCRET: {txtTotal.Text}₺
ALINAN KAPORA: {txtDeposit.Text}₺
ALINACAK ÜCRET: {txtDue.Text}₺
REZERVASYON SORUMLUSU: {cboEmployee.Text}
                                                     
Pyramid Sapanca
-Ücret iade hakkımız bulunmamaktadır tarih değişikliği için son 2 haricinde yapılmalıdır tek seferlik tarih değişikliği sağlanabilir.
Açıklama kısmı isim soy isim yazmanızı ve işlem dekontunu bizimle paylaşmanızı rica edeceğiz.
30 dakika içerisinde ödeme yapmanız gerekmektedir aksi takdirde opsiyonunuz iptal olacaktır.";



            Clipboard.SetText(msg);
            MessageBox.Show("Metin kopyalandı!", "Bilgi");
        }
        private void btnCopyFrontdesk_Click(object sender, EventArgs e)
        {
            string msg =
        $@"ODA TİPİ: {cboRoomType.Text}
İSİM SOYİSİM: {txtFirstName.Text} {txtLastName.Text}
TEL NO: {txtPhone.Text}
GİRİŞ: {dtpCheckIn.Value:dd.MM.yyyy}
ÇIKIŞ: {dtpCheckOut.Value:dd.MM.yyyy}
KİŞİ SAYISI: {numAdult.Value}Y
TOPLAM ÜCRET: {txtTotal.Text}₺
ALINAN KAPORA: {txtDeposit.Text}₺
ALINACAK ÜCRET: {txtDue.Text}₺
REZERVASYON SORUMLUSU: {cboEmployee.Text}
(Ödeme {cboAccount.Text} olarak tahsil edilmiştir.)";

            Clipboard.SetText(msg);
            MessageBox.Show("Metin kopyalandı!", "Bilgi");
        }


    }

}
