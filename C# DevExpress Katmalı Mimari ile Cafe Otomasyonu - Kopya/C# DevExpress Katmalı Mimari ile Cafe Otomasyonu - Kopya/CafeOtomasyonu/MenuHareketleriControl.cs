using System;
using System.Data;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class MenuHareketleriControl : UserControl
    {
        private DataTable _hareketTablosu;

        public MenuHareketleriControl()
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
                dataGridView.Columns[2].Width = 150;  // Menü/Kategori Adı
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
            _hareketTablosu.Columns.Add("Menü/Kategori Adı", typeof(string));
            _hareketTablosu.Columns.Add("İşlem Türü", typeof(string));
            _hareketTablosu.Columns.Add("Açıklama", typeof(string));
            _hareketTablosu.Columns.Add("Kullanıcı", typeof(string));

            dataGridView.DataSource = _hareketTablosu;
        }

        private void OrnekVerileriYukle()
        {
            string bugun = DateTime.Now.ToString("dd.MM.yyyy");
            string dun = DateTime.Now.AddDays(-1).ToString("dd.MM.yyyy");

            _hareketTablosu.Rows.Add(2001, bugun + " 10:30", "Sıcak İçecekler", "Kategori Eklendi", "Sıcak İçecekler kategorisi menüye eklendi.", "Admin");
            _hareketTablosu.Rows.Add(2002, bugun + " 10:35", "Filtre Kahve", "Ürün Eklendi", "Sıcak İçecekler kategorisine Filtre Kahve eklendi.", "Admin");
            _hareketTablosu.Rows.Add(2003, bugun + " 11:15", "Türk Kahvesi", "Fiyat Güncellendi", "Fiyat 50 TL\'den 60 TL\'ye çıkarıldı.", "Admin");
            _hareketTablosu.Rows.Add(2004, dun   + " 14:20", "Tatlılar", "İçerik Silindi", "Eski kampanya menüsü pasife alındı.", "Admin");
            _hareketTablosu.Rows.Add(2005, dun   + " 16:30", "Soğuk İçecekler", "Kategori Eklendi", "Soğuk İçecekler kategorisi listeye eklendi.", "Admin");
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
            Tools.ExportHelper.ExportToPdfOrHtml(dataGridView, "Menü Hareketleri Raporu");
        }

        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            Tools.ExportHelper.ExportToExcel(dataGridView, "MenuHareketleri");
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            _hareketTablosu.Clear();
            OrnekVerileriYukle();
        }
    }
}
