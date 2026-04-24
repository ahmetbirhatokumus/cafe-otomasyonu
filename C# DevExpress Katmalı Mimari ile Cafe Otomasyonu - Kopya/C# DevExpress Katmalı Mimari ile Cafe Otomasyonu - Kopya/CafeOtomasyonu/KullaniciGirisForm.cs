using System;
using System.Windows.Forms;
using System.Data;

namespace CafeOtomasyonu
{
    public partial class KullaniciGirisForm : Form
    {
        public KullaniciGirisForm()
        {
            InitializeComponent();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string query = $"SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = '{txtKullaniciAdi.Text}' AND Parola = '{txtParola.Text}'";
            DataTable dt = DatabaseHelper.GetDataTable(query);

            if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkKaydol_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var frm = new KullaniciKayitForm();
            frm.ShowDialog();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnParolamiUnuttum_Click(object sender, EventArgs e)
        {
            var frm = new SifreSifirlaForm();
            frm.ShowDialog();
        }
    }
}
