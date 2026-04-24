using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class MenulerForm : Form
    {
        private DataTable _menuTablosu;

        public MenulerForm()
        {
            InitializeComponent();
            TabloyuKur();
            OrnekVerileriYukle();
        }

        private void TabloyuKur()
        {
            _menuTablosu = new DataTable();
            _menuTablosu.Columns.Add("Id", typeof(int));
            _menuTablosu.Columns.Add("Menü Adı", typeof(string));
            _menuTablosu.Columns.Add("Açıklama", typeof(string));

            dataGridView.DataSource = _menuTablosu;
            
            // Kolon ayarları
            if (dataGridView.Columns.Count >= 3)
            {
                dataGridView.Columns[0].Width = 50;  // Id
                dataGridView.Columns[1].Width = 200; // Menu Adi
                dataGridView.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Aciklama
            }

            // Başlık ayarları
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView.ColumnHeadersHeight = 50;
            dataGridView.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            
            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235);
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Başlıklara tıklanınca sıralama olmasın
            foreach (DataGridViewColumn col in dataGridView.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void OrnekVerileriYukle()
        {
            string query = "SELECT Id, KategoriAdi AS [MenuAdi], Aciklama FROM Menuler";
            DataTable dbTablo = DatabaseHelper.GetDataTable(query);

            foreach (DataRow dr in dbTablo.Rows)
            {
                _menuTablosu.Rows.Add(
                    dr["Id"], 
                    dr["MenuAdi"], 
                    dr["Aciklama"]
                );
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            // Kullanıcının istediği 'Yeni' tuşu işlevi
            DataRow yeniSatir = _menuTablosu.NewRow();
            yeniSatir["Id"] = _menuTablosu.Rows.Count > 0 ? Convert.ToInt32(_menuTablosu.Rows[_menuTablosu.Rows.Count - 1]["Id"]) + 1 : 1;
            yeniSatir["Menü Adı"] = "";
            yeniSatir["Açıklama"] = "";
            _menuTablosu.Rows.Add(yeniSatir);

            int sonSatir = dataGridView.Rows.Count - 1;
            if(sonSatir >= 0)
            {
                dataGridView.ClearSelection();
                dataGridView.Rows[sonSatir].Selected = true;
                dataGridView.CurrentCell = dataGridView.Rows[sonSatir].Cells["Menü Adı"];
                dataGridView.BeginEdit(true);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null && !dataGridView.CurrentRow.IsNewRow)
            {
                if (MessageBox.Show("Seçili menüyü silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dataGridView.Rows.Remove(dataGridView.CurrentRow);
                }
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            dataGridView.EndEdit();
            MessageBox.Show("Menü değişiklikleri kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panelIslemler_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
