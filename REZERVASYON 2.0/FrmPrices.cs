using REZERVASYON_2._0.Models;
using REZERVASYON_2._0.Services;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace REZERVASYON_2._0
{
    public partial class FrmPrices : Form
    {
        private readonly ContextMenuStrip _ctxList = new();
        private readonly ContextMenuStrip _ctxItem = new();

        public FrmPrices()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            StartPosition = FormStartPosition.CenterParent;

            txtCreatedAt.ReadOnly = true;
            txtCreatedAt.BackColor = System.Drawing.Color.Gainsboro;

            dtpCheckIn.Format = DateTimePickerFormat.Custom;
            dtpCheckOut.Format = DateTimePickerFormat.Custom;
            dtpCheckIn.CustomFormat = dtpCheckOut.CustomFormat = "dd.MM.yyyy";

            SetupContextMenus();
            WireEvents();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RebuildTree();

            if (treePrices.Nodes.Count > 0)
                treePrices.SelectedNode = treePrices.Nodes[0];
        }
        // EVENT BAĞLANTILARI
        private void WireEvents()
        {
            btnSave.Click += (_, __) => SaveHeader();
            treePrices.AfterSelect += (_, __) => LoadHeader();

            treePrices.NodeMouseClick += (s, e) =>
            {
                treePrices.SelectedNode = e.Node;

                if (e.Button != MouseButtons.Right)
                    return;

                if (e.Node.Tag is PriceList)
                    _ctxList.Show(treePrices, e.Location);
                else if (e.Node.Tag is Tuple<PriceList, string>)
                    _ctxItem.Show(treePrices, e.Location);
            };
        }

        // SAĞ TIK MENÜLERİ
        private void SetupContextMenus()
        {
            // Fiyat listesi menüsü
            var miCopy = new ToolStripMenuItem("Fiyat Mesajını Kopyala") { Name = "copy" };
            var miNew = new ToolStripMenuItem("Yeni") { Name = "new" };
            var miDelete = new ToolStripMenuItem("Sil") { Name = "delete" };
            var miDup = new ToolStripMenuItem("Çoğalt") { Name = "dup" };
            var miUp = new ToolStripMenuItem("Yukarı Taşı") { Name = "up" };
            var miDown = new ToolStripMenuItem("Aşağı Taşı") { Name = "down" };
            var miAddRoom = new ToolStripMenuItem("Oda Fiyatı Ekle") { Name = "addRoom" };

            _ctxList.Items.AddRange(new ToolStripItem[]
            {
                miCopy, miNew, miDelete, miDup, miUp, miDown, miAddRoom
            });

            _ctxList.ItemClicked += (s, e) =>
            {
                switch (e.ClickedItem.Name)
                {
                    case "copy": CopyMessage(); break;
                    case "new": NewList(); break;
                    case "delete": DeleteList(); break;
                    case "dup": DuplicateList(); break;
                    case "up": MoveList(-1); break;
                    case "down": MoveList(1); break;
                    case "addRoom": AddRoomPrice(); break;
                }
            };

            // Oda tipi menüsü
            var miEdit = new ToolStripMenuItem("Fiyat Düzenle") { Name = "edit" };
            var miItemDelete = new ToolStripMenuItem("Sil") { Name = "deleteItem" };
            var miItemDup = new ToolStripMenuItem("Çoğalt") { Name = "dupItem" };

            _ctxItem.Items.AddRange(new ToolStripItem[]
            {
                miEdit, miItemDelete, miItemDup
            });

            _ctxItem.ItemClicked += (s, e) =>
            {
                switch (e.ClickedItem.Name)
                {
                    case "edit": EditRoomPrice(); break;
                    case "deleteItem": DeleteRoomPrice(); break;
                    case "dupItem": DuplicateRoomPrice(); break;
                }
            };
        }

        // TREEVIEW YENİLE
        private void RebuildTree()
        {
            treePrices.BeginUpdate();
            treePrices.Nodes.Clear();

            foreach (var list in AppData.PriceLists)
            {
                var parent = new TreeNode(list.Title) { Tag = list };

                foreach (var kv in list.Items)
                {
                    var plan = kv.Value;
                    string text = $"{kv.Key} - {plan.Weekday}/{plan.Weekend}";
                    parent.Nodes.Add(new TreeNode(text)
                    {
                        Tag = Tuple.Create(list, kv.Key)
                    });
                }

                treePrices.Nodes.Add(parent);
            }

            treePrices.ExpandAll();
            treePrices.EndUpdate();
        }
        // HEADER YÜKLEME
        private void LoadHeader()
        {
            if (treePrices.SelectedNode?.Tag is not PriceList list)
            {
                txtCreatedAt.Text = "";
                txtTitle.Text = "";
                return;
            }

            txtCreatedAt.Text = list.CreatedAt.ToString("dd.MM.yyyy");
            txtTitle.Text = list.Title;
            dtpCheckIn.Value = list.CheckIn;
            dtpCheckOut.Value = list.CheckOut;
        }

        // HEADER KAYDETME
        private void SaveHeader()
        {
            if (treePrices.SelectedNode?.Tag is not PriceList list)
                return;

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Başlık zorunludur.");
                return;
            }

            list.Title = txtTitle.Text.Trim();
            list.CheckIn = dtpCheckIn.Value.Date;
            list.CheckOut = dtpCheckOut.Value.Date;

            AppData.SavePrices();
            RebuildTree();
        }

        // FİYAT LİSTESİ İŞLEMLERİ
        private PriceList? SelectedList =>
            treePrices.SelectedNode?.Tag as PriceList
            ?? (treePrices.SelectedNode?.Tag as Tuple<PriceList, string>)?.Item1;

        private string? SelectedRoomType =>
            (treePrices.SelectedNode?.Tag as Tuple<PriceList, string>)?.Item2;

        private void NewList()
        {
            var pl = new PriceList
            {
                Title = "Yeni Fiyat Listesi",
                CreatedAt = DateTime.Now,
                CheckIn = DateTime.Today,
                CheckOut = DateTime.Today.AddDays(1),
                Items = new()
            };

            AppData.PriceLists.Add(pl);
            AppData.SavePrices();
            RebuildTree();
        }

        private void DeleteList()
        {
            if (SelectedList is not PriceList pl) return;

            if (MessageBox.Show($"\"{pl.Title}\" silinsin mi?",
                "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            AppData.PriceLists.Remove(pl);
            AppData.SavePrices();
            RebuildTree();
        }

        private void DuplicateList()
        {
            if (SelectedList is not PriceList pl) return;

            var copy = new PriceList
            {
                Title = pl.Title + " (Kopya)",
                CreatedAt = pl.CreatedAt,
                CheckIn = pl.CheckIn,
                CheckOut = pl.CheckOut,
                Items = pl.Items.ToDictionary(
                    x => x.Key,
                    x => new PricePlan
                    {
                        Weekday = x.Value.Weekday,
                        Weekend = x.Value.Weekend
                    })
            };

            AppData.PriceLists.Add(copy);
            AppData.SavePrices();
            RebuildTree();
        }

        private void MoveList(int delta)
        {
            if (SelectedList is not PriceList pl) return;

            var list = AppData.PriceLists;
            int i = list.IndexOf(pl);
            int j = Math.Clamp(i + delta, 0, list.Count - 1);
            if (i == j) return;

            list.RemoveAt(i);
            list.Insert(j, pl);

            AppData.SavePrices();
            RebuildTree();
        }
        // ODA FİYATLARI
        private void AddRoomPrice()
        {
            var pl = SelectedList;
            if (pl == null) return;

            var dlg = new RoomPriceEditorDialog("Yeni Fiyat", "Standart", 0, false);
            if (dlg.ShowDialog() != DialogResult.OK) return;

            string key = dlg.RoomType;

            if (!pl.Items.ContainsKey(key))
                pl.Items[key] = new PricePlan();

            if (dlg.IsWeekend)
                pl.Items[key].Weekend = dlg.Price;
            else
                pl.Items[key].Weekday = dlg.Price;

            AppData.SavePrices();
            RebuildTree();
        }

        private void EditRoomPrice()
        {
            var pl = SelectedList;
            var key = SelectedRoomType;
            if (pl == null || key == null) return;

            var plan = pl.Items[key];

            var dlg = new RoomPriceEditorDialog(key, key, plan.Weekday, false);
            if (dlg.ShowDialog() != DialogResult.OK) return;

            string newKey = dlg.RoomType;

            if (newKey != key)
            {
                pl.Items.Remove(key);
                pl.Items[newKey] = plan;
                key = newKey;
            }

            if (dlg.IsWeekend)
                plan.Weekend = dlg.Price;
            else
                plan.Weekday = dlg.Price;

            AppData.SavePrices();
            RebuildTree();
        }

        private void DeleteRoomPrice()
        {
            var pl = SelectedList;
            var key = SelectedRoomType;
            if (pl == null || key == null) return;

            if (MessageBox.Show($"\"{key}\" silinsin mi?",
                "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            pl.Items.Remove(key);
            AppData.SavePrices();
            RebuildTree();
        }

        private void DuplicateRoomPrice()
        {
            var pl = SelectedList;
            var key = SelectedRoomType;
            if (pl == null || key == null) return;

            var plan = pl.Items[key];
            string copyKey = key + " (Kopya)";

            pl.Items[copyKey] = new PricePlan
            {
                Weekday = plan.Weekday,
                Weekend = plan.Weekend
            };

            AppData.SavePrices();
            RebuildTree();
        }

        // MESAJ KOPYALAMA
        private void CopyMessage()
        {
            var pl = SelectedList;
            if (pl == null) return;

            var sb = new System.Text.StringBuilder();
            sb.AppendLine(pl.Title);
            sb.AppendLine($"Check-in:  {pl.CheckIn:dd.MM.yyyy}");
            sb.AppendLine($"Check-out: {pl.CheckOut:dd.MM.yyyy}");
            sb.AppendLine();

            foreach (var kv in pl.Items)
            {
                sb.AppendLine($"{kv.Key}");
                sb.AppendLine($"  Hafta içi:  {kv.Value.Weekday}₺");
                sb.AppendLine($"  Hafta sonu: {kv.Value.Weekend}₺");
                sb.AppendLine();
            }

            Clipboard.SetText(sb.ToString());
            MessageBox.Show("Kopyalandı!");
        }
    }
}
