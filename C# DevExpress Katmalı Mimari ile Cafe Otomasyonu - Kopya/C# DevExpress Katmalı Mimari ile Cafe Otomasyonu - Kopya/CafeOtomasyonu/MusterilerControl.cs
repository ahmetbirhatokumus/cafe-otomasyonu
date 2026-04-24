using System;
using System.Data;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class MusterilerControl : UserControl
    {
        // Durum (State) tutan tablo
        private DataTable _musterilerTablosu;

        public MusterilerControl()
        {
            InitializeComponent();
        }

        private void MusterilerControl_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            if (_musterilerTablosu == null)
            {
                _musterilerTablosu = new DataTable();
                _musterilerTablosu.Columns.Add("Id", typeof(int));
                _musterilerTablosu.Columns.Add("AdSoyad", typeof(string));
                _musterilerTablosu.Columns.Add("Telefon", typeof(string));
                _musterilerTablosu.Columns.Add("Email", typeof(string));
                _musterilerTablosu.Columns.Add("Adres", typeof(string));
                _musterilerTablosu.Columns.Add("Aciklama", typeof(string));
                _musterilerTablosu.Columns.Add("KayitTarihi", typeof(DateTime));

                _musterilerTablosu.Rows.Add(1, "Ahmet Yılmaz", "(532) 111-2233", "ahmet@mail.com", "Merkez/İstanbul", "Sürekli Müşteri", DateTime.Now.AddDays(-10));
                _musterilerTablosu.Rows.Add(2, "Ayşe Demir", "(555) 222-3344", "ayse@mail.com", "Kadıköy/İstanbul", "VIP", DateTime.Now.AddDays(-5));
                _musterilerTablosu.Rows.Add(3, "Mehmet Kaya", "(544) 333-4455", "mehmet@mail.com", "Beşiktaş/İstanbul", "", DateTime.Now.AddDays(-2));
                _musterilerTablosu.Rows.Add(4, "Fatma Çelik", "(533) 444-5566", "fatma@mail.com", "Üsküdar/İstanbul", "Öğrenci İndirimi", DateTime.Now.AddDays(-1));
            }

            dataGridView.DataSource = _musterilerTablosu;

            // Görünüm Ayarları
            dataGridView.Columns["Id"].Visible = false;
            
            dataGridView.Columns["AdSoyad"].HeaderText = "Adı Soyadı";
            dataGridView.Columns["AdSoyad"].Width = 200;

            dataGridView.Columns["Telefon"].HeaderText = "Telefon Numarası";
            dataGridView.Columns["Telefon"].Width = 150;

            dataGridView.Columns["Email"].HeaderText = "E-Posta Adresi";
            dataGridView.Columns["Email"].Width = 200;

            dataGridView.Columns["Adres"].HeaderText = "Adres Bilgisi";
            dataGridView.Columns["Adres"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dataGridView.Columns["Aciklama"].HeaderText = "Açıklama";
            dataGridView.Columns["Aciklama"].Width = 200;
            
            dataGridView.Columns["KayitTarihi"].HeaderText = "Kayıt Tarihi";
            dataGridView.Columns["KayitTarihi"].Width = 150;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            MusteriKayitForm frm = new MusteriKayitForm();
            frm.IsEditMode = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Tabloya dinamik olarak ekle! (En yüksek id'yi bul)
                int yeniId = _musterilerTablosu.Rows.Count > 0 ? Convert.ToInt32(_musterilerTablosu.Compute("max([Id])", string.Empty)) + 1 : 1;
                
                _musterilerTablosu.Rows.Add(yeniId, frm.MusteriAdSoyad, frm.Telefon, frm.Email, frm.Adres, frm.Aciklama, DateTime.Now);
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                DataGridViewRow row = dataGridView.CurrentRow;
                
                MusteriKayitForm frm = new MusteriKayitForm();
                frm.IsEditMode = true;
                frm.MusteriAdSoyad = row.Cells["AdSoyad"].Value.ToString();
                frm.Telefon = row.Cells["Telefon"].Value?.ToString();
                frm.Email = row.Cells["Email"].Value?.ToString();
                frm.Adres = row.Cells["Adres"].Value?.ToString();
                frm.Aciklama = row.Cells["Aciklama"].Value?.ToString();
                
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Seçili satırdaki verileri yeniler ile değiştir
                    row.Cells["AdSoyad"].Value = frm.MusteriAdSoyad;
                    row.Cells["Telefon"].Value = frm.Telefon;
                    row.Cells["Email"].Value = frm.Email;
                    row.Cells["Adres"].Value = frm.Adres;
                    row.Cells["Aciklama"].Value = frm.Aciklama;
                }
            }
            else
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz müşteriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                string adSoyad = dataGridView.CurrentRow.Cells["AdSoyad"].Value.ToString();
                DialogResult dr = MessageBox.Show($"{adSoyad} isimli müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    dataGridView.Rows.Remove(dataGridView.CurrentRow);
                    MessageBox.Show("Müşteri başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz müşteriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
