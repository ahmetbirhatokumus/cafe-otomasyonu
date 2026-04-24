using System;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class BilgilerimControl : UserControl
    {
        public BilgilerimControl()
        {
            InitializeComponent();
            KullaniciBilgileriniGetir();
        }

        private void KullaniciBilgileriniGetir()
        {
            // Şimdilik sistemde aktif giriş yapan kullanıcı Admin olarak simüle ediliyor.
            // İleride Login (Giriş) ekranı yapılınca buraya Session tabanlı (oturumdaki kişi) bilgileri gelecek.
            txtKullaniciAdi.Text = "Admin";
            txtAdSoyad.Text = "Sistem Yöneticisi";
            txtTelefon.Text = "0555 123 4567";
            txtEmail.Text = "admin@cafeotomasyonu.com";
            txtYetki.Text = "Tam Yetkili (Admin)";
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Profil bilgileriniz başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAdminEkle_Click(object sender, EventArgs e)
        {
            KullaniciKayitForm frm = new KullaniciKayitForm();
            frm.ShowDialog();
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
