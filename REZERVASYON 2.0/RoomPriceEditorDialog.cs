using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace REZERVASYON_2._0
{
    public partial class RoomPriceEditorDialog : Form
    {
        // Formdan dışarıya dönecek veriler
        public string RoomType => cmbRoomType.Text;
        public int Price => int.TryParse(txtPrice.Text.Trim(), out var p) ? p : 0;
        public bool IsWeekend => chkWeekend.Checked;

        public RoomPriceEditorDialog(string title, string roomType, int price, bool weekend)
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            StartPosition = FormStartPosition.CenterParent;

            // Form başlığı
            Text = title;

            // Combo oda tipleri doldur(zorkodlama),(hardcoded)
            cmbRoomType.Items.AddRange(new[] { "Standart", "Deluxe", "Isıtmalı" });
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;

            // Varsayılan değerleri doldur
            txtTitle.Text = title;
            cmbRoomType.SelectedItem = roomType;
            txtPrice.Text = price.ToString();
            chkWeekend.Checked = weekend;

            // Kaydet butonu
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(RoomType))
                {
                    MessageBox.Show("Lütfen oda tipi seçin.", "Uyarı");
                    return;
                }

                if (Price <= 0)
                {
                    MessageBox.Show("Fiyat geçerli değil.", "Uyarı");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            };
        }

        // Mevcut fiyatları göstermek için
        public void SetInitial(string roomType, int price, bool weekend)
        {
            cmbRoomType.SelectedItem = roomType;
            txtPrice.Text = price.ToString();
            chkWeekend.Checked = weekend;
        }
    }
}
