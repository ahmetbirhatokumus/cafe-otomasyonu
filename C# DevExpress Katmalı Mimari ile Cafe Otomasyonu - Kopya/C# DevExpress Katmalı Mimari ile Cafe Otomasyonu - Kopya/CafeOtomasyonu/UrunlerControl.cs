using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class UrunlerControl : UserControl
    {
        private DataTable _urunTablosu;

        public UrunlerControl()
        {
            InitializeComponent();
            TablosunuKur();
            OrnekVerileriYukle();
        }

        private void TablosunuKur()
        {
            _urunTablosu = new DataTable();
            _urunTablosu.Columns.Add("Id",           typeof(int));
            _urunTablosu.Columns.Add("Menü",         typeof(string));
            _urunTablosu.Columns.Add("Ürün Kodu",    typeof(string));
            _urunTablosu.Columns.Add("Ürün Adı",     typeof(string));
            _urunTablosu.Columns.Add("Birim Fiyat1", typeof(decimal));
            _urunTablosu.Columns.Add("Birim Fiyat2", typeof(decimal));
            _urunTablosu.Columns.Add("Birim Fiyat3", typeof(decimal));
            _urunTablosu.Columns.Add("Açıklama",     typeof(string));
            _urunTablosu.Columns.Add("Tarih",        typeof(string));
            _urunTablosu.Columns.Add("Hızlı Satış",  typeof(bool));

            dataGridView.DataSource = _urunTablosu;
            dataGridView.RowHeadersVisible  = false;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.SelectionMode      = DataGridViewSelectionMode.FullRowSelect;

            // Sütun başlıklarına tıklanınca sıralama vb. hiçbir şey olmamasını sağlar
            foreach (DataGridViewColumn col in dataGridView.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // Başlık satırı stili
            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235);
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            
            // Başlıkların yüksekliği ve hizalaması
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView.ColumnHeadersHeight = 50;  // Başlık kutucuklarını büyük yaptık
            
            // Satır içi kaydırmayı kapat ki yazılar alt alta inip kesilmesin
            dataGridView.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Sütunların genel modunu kapatıp, tek tek elle yöneteceğiz
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            if (dataGridView.Columns.Count >= 10)
            {
                // Sütunları daha geniş yapıyoruz ki yazılar tek satırda rahatça görünsün
                dataGridView.Columns[0].Width = 45;   // Id
                dataGridView.Columns[1].Width = 130;  // Menü
                dataGridView.Columns[2].Width = 100;  // Ürün Kodu
                dataGridView.Columns[3].Width = 180;  // Ürün Adı
                dataGridView.Columns[4].Width = 110;  // Birim Fiyat1
                dataGridView.Columns[5].Width = 110;  // Birim Fiyat2
                dataGridView.Columns[6].Width = 110;  // Birim Fiyat3
                
                // Açıklama sütunu ekranın geri kalan TAMAMINI kaplasın
                dataGridView.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                // Sondakiler yine geniş ve sabit
                dataGridView.Columns[8].Width = 110;  // Tarih
                dataGridView.Columns[9].Width = 100;  // Hızlı Satış
            }
        }

        private void Ekle(int id, string menu, string kod, string ad,
                          decimal f1, decimal f2, decimal f3, string aciklama, string tarih, bool hab = false)
            => _urunTablosu.Rows.Add(id, menu, kod, ad, f1, f2, f3, aciklama, tarih, hab);

        private void OrnekVerileriYukle()
        {
            string query = @"SELECT u.Id, m.KategoriAdi AS [Menu], u.UrunAdi AS [UrunAdi], 
                             u.BirimFiyati AS [BirimFiyat], u.Aciklama, u.Durum 
                             FROM Urunler u 
                             LEFT JOIN Menuler m ON u.KategoriId = m.Id";
            DataTable dbTablo = DatabaseHelper.GetDataTable(query);

            foreach (DataRow dr in dbTablo.Rows)
            {
                _urunTablosu.Rows.Add(
                    dr["Id"], 
                    dr["Menu"], 
                    "", // Ürün Kodu (DB'de yok)
                    dr["UrunAdi"], 
                    dr["BirimFiyat"], 
                    0,  // Birim Fiyat2
                    0,  // Birim Fiyat3
                    dr["Aciklama"], 
                    "", // Tarih
                    dr["Durum"]
                );
            }
        }

        // ---- İşlem butonları ----
        private void btnYeni_Click(object sender, EventArgs e)
        {
            DataRow yeniUrun = _urunTablosu.NewRow();
            var frm = new UrunKayitForm(yeniUrun);
            frm.ShowDialog();
            
            if (frm.Kaydedildi)
            {
                // Id'yi otomatik veriyoruz
                yeniUrun["Id"] = _urunTablosu.Rows.Count + 1;
                
                // Kaydedilmişse tabloya ekle
                _urunTablosu.Rows.Add(yeniUrun);

                // Eklenen satıra odaklan
                dataGridView.ClearSelection();
                int son = dataGridView.Rows.Count - 1;
                if (son >= 0) dataGridView.Rows[son].Selected = true;
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null || dataGridView.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz ürünü seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // DataTable'daki index ile DataGridView index'i sıralama yoksa uyuşur. Değişkeni güvenle alalım.
            DataRowView rowView = dataGridView.CurrentRow.DataBoundItem as DataRowView;
            if (rowView != null)
            {
                var frm = new UrunKayitForm(rowView.Row);
                frm.ShowDialog();
                // Kaydedildiyse DataRow zaten güncellendi (referans olarak). Tablo görünümü otomatik güncellenir.
            }
        }
        private void btnYenileListele_Click(object sender, EventArgs e) { _urunTablosu.Clear(); OrnekVerileriYukle(); }
        private void btnMasaHareketleri_Click(object sender, EventArgs e) { /* ileride */ }
        private void btnKaydet_Click(object sender, EventArgs e)        { MessageBox.Show("Kaydedildi."); }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null && !dataGridView.CurrentRow.IsNewRow)
            {
                _urunTablosu.Rows.RemoveAt(dataGridView.CurrentRow.Index);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            if (this.Parent is DevExpress.XtraTab.XtraTabPage tab)
                tab.TabControl.TabPages.Remove(tab);
        }
    }
}
