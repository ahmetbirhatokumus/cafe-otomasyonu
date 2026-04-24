using System;
using System.Data;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class UrunHareketleriControl : UserControl
    {
        private DataTable _hareketTablosu;

        public UrunHareketleriControl()
        {
            InitializeComponent();
            TabloKur();
            OrnekVerileriYukle();

            // Olayları bağla
            btnFiltrele.Click += BtnFiltrele_Click;
            
            // Grid Sütun Genişlikleri Ayarları
            if (dataGridView.Columns.Count >= 6)
            {
                dataGridView.Columns[0].Width = 80;   // Hareket ID
                dataGridView.Columns[1].Width = 140;  // Tarih / Saat
                dataGridView.Columns[2].Width = 150;  // Ürün Adı
                dataGridView.Columns[3].Width = 150;  // İşlem Türü
                dataGridView.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Açıklama
                dataGridView.Columns[5].Width = 130;  // Kullanıcı
            }
        }

        private void TabloKur()
        {
            _hareketTablosu = new DataTable();
            _hareketTablosu.Columns.Add("Hareket ID", typeof(int));
            _hareketTablosu.Columns.Add("Tarih / Saat", typeof(string));
            _hareketTablosu.Columns.Add("Ürün Adı", typeof(string));
            _hareketTablosu.Columns.Add("İşlem Türü", typeof(string));
            _hareketTablosu.Columns.Add("Açıklama", typeof(string));
            _hareketTablosu.Columns.Add("Kullanıcı", typeof(string));

            dataGridView.DataSource = _hareketTablosu;
        }

        private void OrnekVerileriYukle()
        {
            string bugun = DateTime.Now.ToString("dd.MM.yyyy");
            string dun = DateTime.Now.AddDays(-1).ToString("dd.MM.yyyy");

            _hareketTablosu.Rows.Add(3001, bugun + " 09:12", "Coca Cola", "Stok Güncellendi", "Stoklara 50 adet yeni giriş yapıldı.", "Admin");
            _hareketTablosu.Rows.Add(3002, bugun + " 10:45", "Tiramisu", "Ürün Eklendi", "Sisteme yeni Tiramisu ürünü tanımlandı.", "Admin");
            _hareketTablosu.Rows.Add(3003, bugun + " 13:00", "Limonata", "Fiyat Güncellendi", "Birim fiyat 45 TL\'den 55 TL\'ye çıkarıldı.", "Admin");
            _hareketTablosu.Rows.Add(3004, dun   + " 17:30", "Mozaik Pasta", "Ürün Silindi", "Ürün satışı durdurulduğu için listeden çıkarıldı.", "Admin");
            _hareketTablosu.Rows.Add(3005, dun   + " 18:05", "Çay", "Stok Güncellendi", "Stok eksiği düzeltmesi yapıldı (+10 Adet).", "Kasiyer_Ayse");
        }

        private void BtnFiltrele_Click(object sender, EventArgs e)
        {
            string secilenTur = cmbIslemTuru.SelectedItem?.ToString() ?? "Tümü";

            if (secilenTur == "Tümü" || string.IsNullOrWhiteSpace(secilenTur))
            {
                _hareketTablosu.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                // İşlem Türü sütununda birebir arama yap
                _hareketTablosu.DefaultView.RowFilter = $"[İşlem Türü] = '{secilenTur}'";
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            if (this.Parent is DevExpress.XtraTab.XtraTabPage tab)
            {
                tab.TabControl.TabPages.Remove(tab);
            }
        }

        private void btnYazdir_Click(object sender, EventArgs e)
        {
            Tools.ExportHelper.ExportToPdfOrHtml(dataGridView, "Ürün Hareketleri Raporu");
        }

        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            Tools.ExportHelper.ExportToExcel(dataGridView, "UrunHareketleri");
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            _hareketTablosu.Clear();
            OrnekVerileriYukle();
            MessageBox.Show("Liste güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
