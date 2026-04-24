using System;
using System.Data;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class OdemeHareketleriControl : UserControl
    {
        public OdemeHareketleriControl()
        {
            InitializeComponent();
        }

        private void OdemeHareketleriControl_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            // Dummy Data
            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("SatisKodu", typeof(string));
            dt.Columns.Add("OdemeTuru", typeof(string));
            dt.Columns.Add("OdenenMiktar", typeof(decimal));
            dt.Columns.Add("Tarih", typeof(DateTime));
            dt.Columns.Add("Kullanici", typeof(string));
            dt.Columns.Add("Aciklama", typeof(string));

            dt.Rows.Add(1, "STS-0010", "Nakit", 250.00m, DateTime.Now.AddHours(-5), "Admin", "Masa 1 hesabı kapatıldı");
            dt.Rows.Add(2, "STS-0011", "Kredi Kartı", 420.50m, DateTime.Now.AddHours(-4), "Garson Ali", "Masa 5 hesabı");
            dt.Rows.Add(3, "STS-0012", "Yemek Çeki", 150.00m, DateTime.Now.AddHours(-2), "Admin", "Masa 12 kısmı ödeme");
            dt.Rows.Add(4, "STS-0013", "Nakit", 85.00m, DateTime.Now.AddHours(-1), "Garson Ayşe", "Paket Servis - Müşteri: Ahmet");
            dt.Rows.Add(5, "STS-0014", "Kredi Kartı", 1200.00m, DateTime.Now.AddMinutes(-30), "Admin", "VIP Salon hesabı");

            dataGridView.DataSource = dt;

            // Görünüm Ayarları
            dataGridView.Columns["Id"].Visible = false;
            
            dataGridView.Columns["SatisKodu"].HeaderText = "Satış Kodu";
            dataGridView.Columns["SatisKodu"].Width = 120;

            dataGridView.Columns["OdemeTuru"].HeaderText = "Ödeme Türü";
            dataGridView.Columns["OdemeTuru"].Width = 150;

            dataGridView.Columns["OdenenMiktar"].HeaderText = "Ödenen Miktar (₺)";
            dataGridView.Columns["OdenenMiktar"].Width = 150;
            dataGridView.Columns["OdenenMiktar"].DefaultCellStyle.Format = "C2";

            dataGridView.Columns["Tarih"].HeaderText = "İşlem Tarihi";
            dataGridView.Columns["Tarih"].Width = 150;
            dataGridView.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

            dataGridView.Columns["Kullanici"].HeaderText = "İşlemi Yapan";
            dataGridView.Columns["Kullanici"].Width = 150;

            dataGridView.Columns["Aciklama"].HeaderText = "Açıklama";
            dataGridView.Columns["Aciklama"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void btnDetay_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                SatisDetayiForm frm = new SatisDetayiForm();
                
                frm.SatisKodu = dataGridView.CurrentRow.Cells["SatisKodu"].Value?.ToString();
                frm.OdemeTuru = dataGridView.CurrentRow.Cells["OdemeTuru"].Value?.ToString();
                
                if (decimal.TryParse(dataGridView.CurrentRow.Cells["OdenenMiktar"].Value?.ToString(), out decimal miktar))
                    frm.OdenenMiktar = miktar;
                    
                if (DateTime.TryParse(dataGridView.CurrentRow.Cells["Tarih"].Value?.ToString(), out DateTime tarih))
                    frm.Tarih = tarih;
                    
                frm.Kullanici = dataGridView.CurrentRow.Cells["Kullanici"].Value?.ToString();
                frm.Aciklama = dataGridView.CurrentRow.Cells["Aciklama"].Value?.ToString();

                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Lütfen detayını görmek istediğiniz ödeme hareketini seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnYazdir_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                Tools.ExportHelper.ExportToPdfOrHtml(dataGridView, "Ödeme Fişi " + dataGridView.CurrentRow.Cells["SatisKodu"].Value.ToString());
            }
            else
            {
                MessageBox.Show("Lütfen yazdırmak istediğiniz ödeme hareketini seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            dataGridView.DataSource = null;
            Listele();
            MessageBox.Show("Ödeme hareketleri listesi başarıyla yenilendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                string satisKodu = dataGridView.CurrentRow.Cells["SatisKodu"].Value.ToString();
                DialogResult dr = MessageBox.Show($"{satisKodu} kodlu satısa ait ödeme hareketini silmek istediğinize emin misiniz?\n\nUyarı: Bu işlem muhasebe kayıtlarını etkileyebilir!", "Kritik Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes)
                {
                    MessageBox.Show("Ödeme hareketi sistemden silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele();
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz ödeme hareketini seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            if (this.Parent is DevExpress.XtraTab.XtraTabPage tab)
            {
                if (tab.Parent is DevExpress.XtraTab.XtraTabControl tabControl)
                {
                    tabControl.TabPages.Remove(tab);
                }
            }
        }
    }
}
