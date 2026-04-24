using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class SatislarControl : UserControl
    {
        private DataTable _satisTablosu;

        public SatislarControl()
        {
            InitializeComponent();
            SatisTablosunuKur();
            OrnekVerileriYukle();
            OzetGuncelle();
        }

        // =========================================================
        // TABLO YAPISI — fotoğraftaki sütunlarla birebir
        // =========================================================
        private void SatisTablosunuKur()
        {
            _satisTablosu = new DataTable();
            _satisTablosu.Columns.Add("Id",              typeof(int));
            _satisTablosu.Columns.Add("Satış Kodu",      typeof(string));
            _satisTablosu.Columns.Add("Müşteri Ad Soyad",typeof(string));
            _satisTablosu.Columns.Add("Tutar",           typeof(decimal));
            _satisTablosu.Columns.Add("İndirim Toplamı", typeof(decimal));
            _satisTablosu.Columns.Add("Ödenen",          typeof(decimal));
            _satisTablosu.Columns.Add("Kalan",           typeof(decimal));
            _satisTablosu.Columns.Add("Açıklama",        typeof(string));
            _satisTablosu.Columns.Add("Son İşlem Tarihi",typeof(string));

            dataGridView.DataSource = _satisTablosu;

            // Sütun genişlikleri
            if (dataGridView.Columns.Count >= 9)
            {
                dataGridView.Columns[0].Width = 40;   // Id
                dataGridView.Columns[1].Width = 90;   // Satış Kodu
                dataGridView.Columns[2].Width = 160;  // Müşteri Ad Soyad
                dataGridView.Columns[3].Width = 90;   // Tutar
                dataGridView.Columns[4].Width = 120;  // İndirim Toplamı
                dataGridView.Columns[5].Width = 80;   // Ödenen
                dataGridView.Columns[6].Width = 80;   // Kalan
                dataGridView.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Açıklama
                dataGridView.Columns[8].Width = 120;  // Son İşlem Tarihi

                // Tutar sütunlarına para formatı
                foreach (int i in new[] { 3, 4, 5, 6 })
                {
                    dataGridView.Columns[i].DefaultCellStyle.Format = "₺#,##0.00";
                    dataGridView.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        // =========================================================
        // ÖRNEK VERİLER — fotoğraftaki kayıtlar
        // =========================================================
        private void OrnekVerileriYukle()
        {
            _satisTablosu.Rows.Add(2, "Satış1", "Kemal Yıldırım", 27.25m, 4.75m, 15.00m,  7.50m,  "",                  "12.12.2021");
            _satisTablosu.Rows.Add(3, "Satış5", "",               16.25m, 2.00m, 14.25m, 60.00m,  "",                  "14.12.2021");
            _satisTablosu.Rows.Add(4, "Satış3", "",               10.50m, 0.00m, 10.50m,  0.00m,  "",                  "12.12.2021");
            _satisTablosu.Rows.Add(5, "Satış2", "Asya Demir",     32.75m, 6.00m,  0.00m, 26.75m,  "",                  "14.12.2021");
            _satisTablosu.Rows.Add(6, "Satış6", "Asya Demir",     68.75m,12.15m, 25.75m, 30.85m, "Deneme Satış-6",     "17.12.2021");
            _satisTablosu.Rows.Add(7, "Satış4", "",               19.50m, 2.00m, 17.50m,  0.00m,  "",                  "17.12.2021");
            _satisTablosu.Rows.Add(8, "Satış7", "Kemal Yıldırım", 24.50m, 3.00m, 15.00m,  6.50m, "Deneme Satış-7",    "18.12.2021");
        }

        // =========================================================
        // ÖZET BAR — Kayıt, Tutar, İndirim, Ödenen, Kalan
        // =========================================================
        private void OzetGuncelle()
        {
            int    kayit    = _satisTablosu.Rows.Count;
            decimal tutar   = 0, indirim = 0, odenen = 0, kalan = 0;

            foreach (DataRow row in _satisTablosu.Rows)
            {
                tutar   += Convert.ToDecimal(row["Tutar"]);
                indirim += Convert.ToDecimal(row["İndirim Toplamı"]);
                odenen  += Convert.ToDecimal(row["Ödenen"]);
                kalan   += Convert.ToDecimal(row["Kalan"]);
            }

            lblKayit.Text       = $"Kayıt: {kayit}";
            lblOzetTutar.Text   = $"Tutar=₺{tutar:N2}";
            lblOzetIndirim.Text = $"₺{indirim:N2}";
            lblOzetOdenen.Text  = $"₺{odenen:N2}";
            lblOzetKalan.Text   = $"₺{kalan:N2}";
        }

        // =========================================================
        // BUTON OLAYLARI
        // =========================================================
        private void btnSiparisDetaylari_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Lütfen önce bir satış kaydı seçiniz.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var rowView = dataGridView.CurrentRow.DataBoundItem as System.Data.DataRowView;
            if (rowView == null) return;

            System.Data.DataRow row = rowView.Row;

            string sKodu    = row["Satış Kodu"].ToString();
            string musteri  = row["Müşteri Ad Soyad"].ToString();
            string aciklama = row["Açıklama"].ToString();
            string tarih    = row["Son İşlem Tarihi"].ToString();

            using (var form = new MasaSiparisleriForm(sKodu, musteri, aciklama, tarih))
                form.ShowDialog(this.ParentForm);
        }

        private void btnOdemeHareketleri_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;
            string sKodu = dataGridView.CurrentRow.Cells["Satış Kodu"].Value?.ToString() ?? "";
            MessageBox.Show($"{sKodu} ödeme hareketleri gösterilecek.", "Ödeme Hareketleri",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnYenileListele_Click(object sender, EventArgs e)
        {
            OzetGuncelle();
        }



        private void btnKapat_Click(object sender, EventArgs e)
        {
            if (this.Parent is DevExpress.XtraTab.XtraTabPage tab)
            {
                tab.TabControl.TabPages.Remove(tab);
            }
        }
    }
}
