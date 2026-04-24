using System;
using System.Data;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class KullaniciHareketleriControl : UserControl
    {
        private DataTable _hareketTablosu;

        public KullaniciHareketleriControl()
        {
            InitializeComponent();
            TabloKur();
            OrnekVerileriYukle();

            // Olayları bağla
            btnFiltrele.Click += BtnFiltrele_Click;
            
            // Grid Sütun Genişlikleri Ayarları
            if (dataGridView.Columns.Count >= 5)
            {
                dataGridView.Columns[0].Width = 80;   // Hareket ID
                dataGridView.Columns[1].Width = 140;  // Tarih / Saat
                dataGridView.Columns[2].Width = 150;  // Kullanıcı
                dataGridView.Columns[3].Width = 160;  // İşlem Türü
                dataGridView.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Açıklama
            }
        }

        private void TabloKur()
        {
            _hareketTablosu = new DataTable();
            _hareketTablosu.Columns.Add("Hareket ID", typeof(int));
            _hareketTablosu.Columns.Add("Tarih / Saat", typeof(string));
            _hareketTablosu.Columns.Add("Kullanıcı", typeof(string));
            _hareketTablosu.Columns.Add("İşlem Türü", typeof(string));
            _hareketTablosu.Columns.Add("Açıklama", typeof(string));

            dataGridView.DataSource = _hareketTablosu;
        }

        private void OrnekVerileriYukle()
        {
            string bugun = DateTime.Now.ToString("dd.MM.yyyy");
            string dun = DateTime.Now.AddDays(-1).ToString("dd.MM.yyyy");

            _hareketTablosu.Rows.Add(4001, bugun + " 08:30", "Admin", "Sisteme Giriş", "Yönetici hesabıyla giriş yapıldı. (IP: 192.168.1.10)");
            _hareketTablosu.Rows.Add(4002, bugun + " 08:45", "Kasiyer_Ayse", "Sisteme Giriş", "Kasiyer terminalinden giriş sağlandı.");
            _hareketTablosu.Rows.Add(4003, bugun + " 11:20", "Admin", "Kullanıcı Eklendi", "Sisteme 'Garson_Ali' adında yeni bir kullanıcı tanımlandı.");
            _hareketTablosu.Rows.Add(4004, bugun + " 13:00", "Admin", "Yetki Değişimi", "'Kasiyer_Ayse' kullanıcısının yetkileri güncellendi.");
            _hareketTablosu.Rows.Add(4005, dun   + " 19:15", "Kasiyer_Fatma", "Şifre Sıfırlama", "Kullanıcı şifremi unuttum üzerinden şifresini sıfırladı.");
            _hareketTablosu.Rows.Add(4006, dun   + " 23:00", "Admin", "Sistemden Çıkış", "Güvenli çıkış yapıldı.");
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
            Tools.ExportHelper.ExportToPdfOrHtml(dataGridView, "Kullanıcı Hareketleri Raporu");
        }

        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            Tools.ExportHelper.ExportToExcel(dataGridView, "KullaniciHareketleri");
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            _hareketTablosu.Clear();
            OrnekVerileriYukle();
            MessageBox.Show("Liste güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
