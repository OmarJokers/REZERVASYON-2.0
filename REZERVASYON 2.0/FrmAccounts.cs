using REZERVASYON_2._0.Models;
using REZERVASYON_2._0.Services;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace REZERVASYON_2._0
{
    public partial class FrmAccounts : Form
    {
        private readonly BindingList<Account> _binding = new();
        private readonly BindingSource _bs = new();
        private readonly ContextMenuStrip _ctx = new();

        public FrmAccounts()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;


            StartPosition = FormStartPosition.CenterParent;

            // Tarih kutuları readonly olsun
            txtCreatedAt.ReadOnly = true;
            txtCreatedAt.BackColor = Color.Gainsboro;

            txtModifiedAt.ReadOnly = true;
            txtModifiedAt.BackColor = Color.Gainsboro;

            // hesapları ekliyom
            foreach (var acc in AppData.Accounts)
                _binding.Add(acc);

            _bs.DataSource = _binding;
            lstAccounts.DisplayMember = nameof(Account.Title);
            lstAccounts.DataSource = _bs;

            SetupContextMenu();
            WireEvents();

            if (_binding.Count > 0)
                lstAccounts.SelectedIndex = 0;
            else
                NewAccount();   // Boşsa yeni kayıda hazır gelsin
        }

        //  OLAY BAĞLANTILARI

        private void WireEvents()
        {
            lstAccounts.SelectedIndexChanged += (_, __) => LoadSelected();
            btnSave.Click += (_, __) => SaveAccount();

            // Sağ tık yapılan itemi de seç (gptye yazdirdim prompt muhendislig desen var)
            lstAccounts.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Right) return;

                int index = lstAccounts.IndexFromPoint(e.Location);
                if (index >= 0 && index < lstAccounts.Items.Count)
                    lstAccounts.SelectedIndex = index;
            };
        }

        private void SetupContextMenu() //buraları da ben duzenledim iyi gozuksun diye
        {
            var miNew    = new ToolStripMenuItem("Yeni")        { Name = "miNew" };
            var miDelete = new ToolStripMenuItem("Sil")         { Name = "miDelete" };
            var miDup    = new ToolStripMenuItem("Çoğalt")      { Name = "miDup" };
            var miUp     = new ToolStripMenuItem("Yukarı Taşı") { Name = "miUp" };
            var miDown   = new ToolStripMenuItem("Aşağı Taşı")  { Name = "miDown" };

            _ctx.Items.AddRange(new ToolStripItem[]
            {
                miNew, miDelete, miDup, miUp, miDown
            });

            _ctx.ItemClicked += (s, e) =>
            {
                switch (e.ClickedItem.Name)
                {
                    case "miNew":    NewAccount(); break;
                    case "miDelete": DeleteAccount(); break;
                    case "miDup":    DuplicateAccount(); break;
                    case "miUp":     MoveAccount(-1); break;
                    case "miDown":   MoveAccount(+1); break;
                }
            };

            lstAccounts.ContextMenuStrip = _ctx;
        }

        //  veri yukleme islemleri
        private void LoadSelected()
        {
            if (lstAccounts.SelectedItem is not Account acc)
            {
                ClearInputs();
                return;
            }

            txtTitle.Text          = acc.Title;
            txtOwner.Text          = acc.Owner;
            txtIBAN.Text           = acc.IBAN;
            txtPaymentMethods.Text = acc.PaymentMethods;

            txtCreatedAt.Text = acc.CreatedAt.ToString("dd.MM.yyyy HH:mm");
            txtModifiedAt.Text = acc.ModifiedAt.HasValue
                               ? acc.ModifiedAt.Value.ToString("dd.MM.yyyy HH:mm")
                               : string.Empty;
        }

        private void ClearInputs()
        {
            txtTitle.Text          = "";
            txtOwner.Text          = "";
            txtIBAN.Text           = "";
            txtPaymentMethods.Text = "";

            var now = DateTime.Now;
            txtCreatedAt.Text = now.ToString("dd.MM.yyyy HH:mm");
            txtModifiedAt.Text = ""; // ilk basta boş
        }

        private void NewAccount()
        {
            lstAccounts.ClearSelected();
            ClearInputs();
            txtTitle.Focus();
        }

        //  VALIDASYON(ne demek oldugunu anlamadım gpt dedi),(sanırım doğrulama)
        private bool ValidateInputs(out string message)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                message = "Başlık (hesap adı) zorunlu.";
                return false;
            }

            var selected = lstAccounts.SelectedItem as Account;
            var exists = _binding.Any(a =>
                a.Title.Equals(txtTitle.Text.Trim(), StringComparison.OrdinalIgnoreCase) &&
                !ReferenceEquals(a, selected));

            if (exists)
            {
                message = "Bu başlıkta bir hesap zaten var.";
                return false;
            }

            message = "";
            return true;
        }

        //  KAYDET / SİL / ÇOĞALT / TAŞI(bunun bi kısaltması vardı SAVE DELETE falan)
        private void SaveAccount()
        {
            if (!ValidateInputs(out var msg))
            {
                MessageBox.Show(msg, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var now  = DateTime.Now;
            var isNew = lstAccounts.SelectedItem is not Account;// hesap yeni mi mini fonksiyonu
            Account acc;

            if (isNew)//yeniyse degistirilen=olusturulma tarihi
            {
                acc = new Account
                {
                    CreatedAt  = now,
                    ModifiedAt = now
                };
                _binding.Add(acc);
            }
            else
            {
                acc = (Account)lstAccounts.SelectedItem!; //degilse degistirilen=now
                acc.ModifiedAt = now;
            }

            acc.Title          = txtTitle.Text.Trim();
            acc.Owner          = txtOwner.Text.Trim();
            acc.IBAN           = txtIBAN.Text.Trim();
            acc.PaymentMethods = txtPaymentMethods.Text.Trim();

            var keep    = acc;
            var ordered = _binding
                .OrderBy(a => a.Title, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            _binding.RaiseListChangedEvents = false;
            _binding.Clear();
            foreach (var a in ordered) _binding.Add(a);
            _binding.RaiseListChangedEvents = true;
            _binding.ResetBindings();

            lstAccounts.SelectedItem = keep;

            AppData.Accounts.Clear();
            AppData.Accounts.AddRange(_binding);
            AppData.SaveAccounts();

            LoadSelected();
            MessageBox.Show("Kaydedildi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void DeleteAccount()
        {
            if (lstAccounts.SelectedItem is not Account acc) return;

            var q = MessageBox.Show(
                $"“{acc.Title}” silinsin mi?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (q != DialogResult.Yes) return;

            _binding.Remove(acc);
            AppData.Accounts.Clear();
            AppData.Accounts.AddRange(_binding);

            AppData.SaveAccounts();

            ClearInputs();
        }

        private void DuplicateAccount()
        {
            if (lstAccounts.SelectedItem is not Account src) return;

            var now  = DateTime.Now;
            var copy = new Account
            {
                Title          = src.Title + " (Kopya)",
                Owner          = src.Owner,
                IBAN           = src.IBAN,
                PaymentMethods = src.PaymentMethods,
                CreatedAt      = src.CreatedAt, 
                ModifiedAt     = now            // cogaltma isleminde de degisitirilen tarih=now
            };

            _binding.Add(copy);

            var ordered = _binding
                .OrderBy(a => a.Title, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            _binding.RaiseListChangedEvents = false;
            _binding.Clear();
            foreach (var a in ordered) _binding.Add(a);
            _binding.RaiseListChangedEvents = true;
            _binding.ResetBindings();

            lstAccounts.SelectedItem = copy;
            AppData.Accounts.Clear();
            AppData.Accounts.AddRange(_binding);
            AppData.SaveAccounts();

        }

        private void MoveAccount(int delta)
        {
            if (lstAccounts.SelectedItem is not Account acc) return;

            var list = _binding.ToList();
            var i    = list.IndexOf(acc);
            var j    = Math.Clamp(i + delta, 0, list.Count - 1);
            if (i == j) return;

            list.RemoveAt(i);
            list.Insert(j, acc);

            _binding.RaiseListChangedEvents = false;
            _binding.Clear();
            foreach (var a in list) _binding.Add(a);
            _binding.RaiseListChangedEvents = true;
            _binding.ResetBindings();

            lstAccounts.SelectedItem = acc;
            AppData.Accounts.Clear();
            AppData.Accounts.AddRange(_binding);
            AppData.SaveAccounts();

        }

    }
}
