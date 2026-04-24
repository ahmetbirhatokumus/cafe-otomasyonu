using System;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class KullaniciKayitForm : Form
    {
        private int _kullaniciId = 0;

        public KullaniciKayitForm()
        {
            InitializeComponent();
            lblBaslik.Text = "Yeni Kullanıcı Kayıt Sayfası";
        }

        // Güncelleme işlemi için Constructor
        public KullaniciKayitForm(int id, string adSoyad, string telefon, string adres, string email, string gorevi, string kullaniciAdi, bool aktifMi)
        {
            InitializeComponent();

            _kullaniciId = id;
            lblBaslik.Text = $"{kullaniciAdi} Bilgileri Sayfası";

            txtAdSoyad.Text = adSoyad;
            txtTelefon.Text = telefon;
            txtAdres.Text = adres;
            txtEmail.Text = email;
            txtGorevi.Text = gorevi;
            txtKullaniciAdi.Text = kullaniciAdi;
            toggleDurum.IsOn = aktifMi;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Parola kontrolleri
            if (!string.IsNullOrEmpty(txtParola.Text) && txtParola.Text != txtParolaTekrar.Text)
            {
                MessageBox.Show("Parolalar birbiriyle uyuşmuyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Kullanıcı bilgileri başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }


        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
