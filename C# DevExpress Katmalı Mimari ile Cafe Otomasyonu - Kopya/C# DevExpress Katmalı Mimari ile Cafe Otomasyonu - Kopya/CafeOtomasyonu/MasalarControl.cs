using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class MasalarControl : UserControl
    {
        private DataTable _masaTablosu;

        public MasalarControl()
        {
            InitializeComponent();
            TablosunuKur();
            OrnekVerileriYukle();
        }

        private void TablosunuKur()
        {
            _masaTablosu = new DataTable();
            _masaTablosu.Columns.Add("Id", typeof(int));
            _masaTablosu.Columns.Add("Masa", typeof(string));
            _masaTablosu.Columns.Add("Aciklama", typeof(string));
            _masaTablosu.Columns.Add("Durumu", typeof(bool));
            _masaTablosu.Columns.Add("Rezerve Mi", typeof(bool));
            _masaTablosu.Columns.Add("Eklenme Tarihi", typeof(string));
            _masaTablosu.Columns.Add("Son Islem Tarihi", typeof(string));
            _masaTablosu.Columns.Add("Kullanici", typeof(string));
            _masaTablosu.Columns.Add("Islem", typeof(string));

            dataGridView.DataSource = _masaTablosu;

            // Başlık ayarları
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView.ColumnHeadersHeight = 50;
            dataGridView.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            
            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235);
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Sütun genişlikleri
            if (dataGridView.Columns.Count >= 9)
            {
                dataGridView.Columns[0].Width = 50;  // Id
                dataGridView.Columns[1].Width = 100; // Masa
                dataGridView.Columns[2].Width = 250; // Aciklama
                dataGridView.Columns[3].Width = 90;  // Durumu
                dataGridView.Columns[4].Width = 110; // Rezerve Mi
                dataGridView.Columns[5].Width = 140; // Eklenme Tarihi
                dataGridView.Columns[6].Width = 140; // Son Islem Tarihi
                dataGridView.Columns[7].Width = 120; // Kullanici
                dataGridView.Columns[8].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Islem
            }

            foreach (DataGridViewColumn col in dataGridView.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void OrnekVerileriYukle()
        {
            // Veritabanından verileri çekiyoruz
            string query = "SELECT Id, MasaAdi AS Masa, Aciklama, Durum AS Durumu FROM Masalar";
            DataTable dbTablo = DatabaseHelper.GetDataTable(query);

            // Mevcut tabloya verileri aktaralım veya direkt bind edelim
            // Mevcut sütun yapısını bozmamak için satır satır ekleyelim (basitlik için)
            foreach (DataRow dr in dbTablo.Rows)
            {
                _masaTablosu.Rows.Add(
                    dr["Id"], 
                    dr["Masa"], 
                    dr["Aciklama"], 
                    dr["Durumu"], 
                    false, // Rezerve Mi (varsayılan)
                    "",    // Eklenme Tarihi
                    "",    // Son Islem Tarihi
                    "",    // Kullanici
                    ""     // Islem
                );
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            var frm = new MasaKayitForm();
            frm.ShowDialog();
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            var frm = new MasaKayitForm();
            frm.ShowDialog();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            _masaTablosu.Clear();
            OrnekVerileriYukle();
        }

        private void btnDurumDegistir_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null && !dataGridView.CurrentRow.IsNewRow)
            {
                var drv = dataGridView.CurrentRow.DataBoundItem as DataRowView;
                if (drv != null)
                {
                    bool mevcut = Convert.ToBoolean(drv["Durumu"]);
                    drv["Durumu"] = !mevcut;
                }
            }
        }

        private void btnRezervDegistir_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null && !dataGridView.CurrentRow.IsNewRow)
            {
                var drv = dataGridView.CurrentRow.DataBoundItem as DataRowView;
                if (drv != null)
                {
                    bool mevcut = Convert.ToBoolean(drv["Rezerve Mi"]);
                    drv["Rezerve Mi"] = !mevcut;
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null && !dataGridView.CurrentRow.IsNewRow)
            {
                if (MessageBox.Show("Seçili masayı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dataGridView.Rows.Remove(dataGridView.CurrentRow);
                }
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            // Bu bir UserControl olduğu için ana formdaki TabPage üzerinden kapatılır.
            var tabControl = this.Parent?.Parent as DevExpress.XtraTab.XtraTabControl;
            if (tabControl != null && this.Parent is DevExpress.XtraTab.XtraTabPage tabPage)
            {
                tabControl.TabPages.Remove(tabPage);
            }
        }
    }
}
