using System;
using System.Data;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class MasaHareketleriControl : UserControl
    {
        private DataTable _hareketTablosu;

        public MasaHareketleriControl()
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
                dataGridView.Columns[2].Width = 120;  // Masa Adı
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
            _hareketTablosu.Columns.Add("Masa Adı", typeof(string));
            _hareketTablosu.Columns.Add("İşlem Türü", typeof(string));
            _hareketTablosu.Columns.Add("Açıklama", typeof(string));
            _hareketTablosu.Columns.Add("Kullanıcı", typeof(string));

            dataGridView.DataSource = _hareketTablosu;
        }

        private void OrnekVerileriYukle()
        {
            string bugun = DateTime.Now.ToString("dd.MM.yyyy");
            string dun = DateTime.Now.AddDays(-1).ToString("dd.MM.yyyy");

            _hareketTablosu.Rows.Add(1001, bugun + " 14:30", "Bahçe-1", "Masa Açıldı", "Müşteri girişi yapıldı.", "Garson_Ali");
            _hareketTablosu.Rows.Add(1002, bugun + " 14:35", "Bahçe-1", "Sipariş Eklendi", "2 Adet Çay, 1 Adet Latte eklendi.", "Garson_Ali");
            _hareketTablosu.Rows.Add(1003, bugun + " 15:10", "Bahçe-1", "Sipariş İptal Edildi", "1 Adet Çay iptal edildi (Sebebi: Müşteri vazgeçti)", "Admin");
            _hareketTablosu.Rows.Add(1004, bugun + " 15:45", "Bahçe-1", "Masa Taşındı", "Bahçe-1 masası, İçeri-5 masasına taşındı.", "Garson_Ali");
            _hareketTablosu.Rows.Add(1005, bugun + " 16:30", "İçeri-5", "Hesap Ödendi", "Nakit ödeme alındı (Toplam: 120 TL).", "Kasiyer_Ayse");
            _hareketTablosu.Rows.Add(1006, dun   + " 18:20", "Teras-3", "Masa Açıldı", "Müşteri girişi yapıldı.", "Garson_Veli");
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
            Tools.ExportHelper.ExportToPdfOrHtml(dataGridView, "Masa Hareketleri Raporu");
        }

        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            Tools.ExportHelper.ExportToExcel(dataGridView, "MasaHareketleri");
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            _hareketTablosu.Clear();
            OrnekVerileriYukle();
            MessageBox.Show("Liste güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
