using System;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class MasaKayitForm : Form
    {
        public MasaKayitForm()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Masa başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void txtAciklama_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
