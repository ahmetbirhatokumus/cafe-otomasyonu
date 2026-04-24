using System;
using System.Data;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class KullanicilarControl : UserControl
    {
        private DataTable _kullaniciTablosu;

        public KullanicilarControl()
        {
            InitializeComponent();
            KullaniciTablosunuKur();
            OrnekVerileriYukle();
        }

        // =========================================================
        // TABLO YAPISI — ekran görüntüsündeki sütunlarla birebir
        // =========================================================
        private void KullaniciTablosunuKur()
        {
            _kullaniciTablosu = new DataTable();
            _kullaniciTablosu.Columns.Add("Id",           typeof(int));
            _kullaniciTablosu.Columns.Add("Ad Soyad",     typeof(string));
            _kullaniciTablosu.Columns.Add("Telefon",      typeof(string));
            _kullaniciTablosu.Columns.Add("Adres",        typeof(string));
            _kullaniciTablosu.Columns.Add("Email",        typeof(string));
            _kullaniciTablosu.Columns.Add("Görevi",       typeof(string));
            _kullaniciTablosu.Columns.Add("Kullanıcı Adı",typeof(string));
            _kullaniciTablosu.Columns.Add("Kayıt Tarihi", typeof(string));
            _kullaniciTablosu.Columns.Add("Aktif Mi",      typeof(bool));
            _kullaniciTablosu.Columns.Add("Admin Mi?",     typeof(bool));

            dataGridView.DataSource = _kullaniciTablosu;

            if (dataGridView.Columns.Count >= 10)
            {
                dataGridView.Columns[0].Width = 40;   // Id
                dataGridView.Columns[1].Width = 150;  // Ad Soyad
                dataGridView.Columns[2].Width = 100;  // Telefon
                dataGridView.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Adres
                dataGridView.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Email
                dataGridView.Columns[5].Width = 120;  // Görevi
                dataGridView.Columns[6].Width = 100;  // Kullanıcı Adı
                dataGridView.Columns[7].Width = 100;  // Kayıt Tarihi
                dataGridView.Columns[8].Width = 70;   // Aktif Mi
                dataGridView.Columns[9].Width = 70;   // Admin Mi?
            }
        }

        // =========================================================
        // ÖRNEK VERİLER — ekran görüntüsündeki kayıtlar
        // =========================================================
        private void OrnekVerileriYukle()
        {
            _kullaniciTablosu.Rows.Add(1, "Deneme Ad Soyad", "554959", "Deneme Adres11111",
                                       "email@gmail.com", "Deneme Görev", "Admin",    "19.01.2022", true,  true);
            _kullaniciTablosu.Rows.Add(4, "User User1",      "111111111", "1111111111",
                                       "1111111@gmail.com", "1111111111", "User1",    "19.01.2022", false, false);
            _kullaniciTablosu.Rows.Add(5, "User User2",      "222222222", "3333333333333",
                                       "22222222222111111111@gm...", "222222222", "User2", "19.01.2022", true, false);
        }

        // =========================================================
        // BUTON OLAYLARI
        // =========================================================
        private void btnYeni_Click(object sender, EventArgs e)
        {
            var frm = new KullaniciKayitForm();
            frm.ShowDialog();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null || dataGridView.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen öncelikle bir kullanıcı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var secili = dataGridView.CurrentRow;
            int id = Convert.ToInt32(secili.Cells["Id"].Value ?? 0);
            string adSoyad = secili.Cells["Ad Soyad"].Value?.ToString() ?? "";
            string telefon = secili.Cells["Telefon"].Value?.ToString() ?? "";
            string adres = secili.Cells["Adres"].Value?.ToString() ?? "";
            string email = secili.Cells["Email"].Value?.ToString() ?? "";
            string gorevi = secili.Cells["Görevi"].Value?.ToString() ?? "";
            string kullaniciAdi = secili.Cells["Kullanıcı Adı"].Value?.ToString() ?? "";
            bool aktifMi = Convert.ToBoolean(secili.Cells["Aktif Mi"].Value ?? false);

            var frm = new KullaniciKayitForm(id, adSoyad, telefon, adres, email, gorevi, kullaniciAdi, aktifMi);
            frm.ShowDialog();
        }

        private void btnRoller_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Lütfen önce bir kullanıcı seçiniz.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kullaniciAdi = dataGridView.CurrentRow.Cells["Kullanıcı Adı"].Value?.ToString() ?? "";
            MessageBox.Show($"{kullaniciAdi} kullanıcısının rolleri düzenlenecek.", "Roller",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            dataGridView.EndEdit();
            MessageBox.Show("Değişiklikler kaydedildi.", "Kaydet",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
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
