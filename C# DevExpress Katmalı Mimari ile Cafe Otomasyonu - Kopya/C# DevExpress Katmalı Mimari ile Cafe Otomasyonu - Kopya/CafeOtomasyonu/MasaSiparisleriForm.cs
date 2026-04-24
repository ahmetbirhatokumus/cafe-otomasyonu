using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class MasaSiparisleriForm : Form
    {
        private string _masaAdi;
        private DataTable _siparisTablosu;
        private DataTable _odemelerTablosu;

        // ---- Normal constructor (Masa Durumları'ndan açılırken) ----
        public MasaSiparisleriForm(string masaAdi)
        {
            _masaAdi = masaAdi;
            OrtakBaslat();
            lblBaslik.Text = masaAdi + " Siparişleri";
            OrnekSiparisleriYukle();
            ToplanlariGuncelle();
        }

        // ---- Satışlar'dan Sipariş Detayları ile açılırken ----
        public MasaSiparisleriForm(string satisKodu, string musteri, string aciklama, string tarih)
        {
            _masaAdi = satisKodu;
            OrtakBaslat();
            lblBaslik.Text   = satisKodu + " - Sipariş Detayları";
            cmbMusteri.Text  = musteri;
            txtAciklama.Text = aciklama;
            if (DateTime.TryParseExact(tarih, "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime dt))
                dtpTarih.Value = dt;

            // ---- Satış koduna göre örnek sipariş verileri yükle ----
            OrnekSiparisVerisiYukle(satisKodu);
            ToplanlariGuncelle();
        }

        // Ortak başlatma — her iki constructor'da çağrılır
        private void OrtakBaslat()
        {
            InitializeComponent();
            this.Text      = "Masa Siparişleri";
            dtpTarih.Value = DateTime.Now;
            SiparisTablosunuKur();
            OdemelerTablosunuKur();
        }

        // =========================================================
        // SİPARİŞ TABLOSU
        // =========================================================
        private void SiparisTablosunuKur()
        {
            _siparisTablosu = new DataTable();
            _siparisTablosu.Columns.Add("Ürün Adı",       typeof(string));
            _siparisTablosu.Columns.Add("Miktarı",        typeof(int));
            _siparisTablosu.Columns.Add("Birim Fiyatı",   typeof(decimal));
            _siparisTablosu.Columns.Add("İndirim Tutarı", typeof(decimal));
            _siparisTablosu.Columns.Add("Tutar",          typeof(decimal));
            _siparisTablosu.Columns.Add("Açıklama",       typeof(string));
            _siparisTablosu.Columns.Add("Tarih",          typeof(string));

            dataGridView.DataSource         = _siparisTablosu;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.SelectionMode      = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.RowHeadersVisible  = false;

            if (dataGridView.Columns.Count >= 8)
            {
                dataGridView.Columns[0].Width = 35;   // Sil
                dataGridView.Columns[1].Width = 160;  // Ürün Adı
                dataGridView.Columns[2].Width = 70;   // Miktarı
                dataGridView.Columns[3].Width = 100;  // Birim Fiyatı
                dataGridView.Columns[4].Width = 120;  // İndirim Tutarı
                dataGridView.Columns[5].Width = 90;   // Tutar
                dataGridView.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Açıklama
                dataGridView.Columns[7].Width = 100;  // Tarih
            }
        }

        // =========================================================
        // ÖDEMELER TABLOSU
        // =========================================================
        private void OdemelerTablosunuKur()
        {
            _odemelerTablosu = new DataTable();
            _odemelerTablosu.Columns.Add("Ödeme Türü", typeof(string));
            _odemelerTablosu.Columns.Add("Ödenen",     typeof(decimal));
            _odemelerTablosu.Columns.Add("Açıklama",   typeof(string));
            _odemelerTablosu.Columns.Add("Tarih",      typeof(string));

            dataGridViewOdemeler.DataSource         = _odemelerTablosu;
            dataGridViewOdemeler.AllowUserToAddRows  = false;
            dataGridViewOdemeler.SelectionMode       = DataGridViewSelectionMode.FullRowSelect;

            if (dataGridViewOdemeler.Columns.Count >= 5)
            {
                dataGridViewOdemeler.Columns[0].Width = 35;   // Sil
                dataGridViewOdemeler.Columns[1].Width = 160;  // Ödeme Türü
                dataGridViewOdemeler.Columns[2].Width = 120;  // Ödenen
                dataGridViewOdemeler.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // Açıklama
                dataGridViewOdemeler.Columns[4].Width = 100;  // Tarih
            }
        }

        private void OrnekSiparisleriYukle()
        {
            EkleSiparisSatiri("Coca Cola kutu", 3, 8.25m, 4.25m, "Açıklama yapılacak.", "15.12.2021");
        }

        // Satışlar sekmesinden açılırken satış koduna göre örnek veri yükler
        private void OrnekSiparisVerisiYukle(string satisKodu)
        {
            switch (satisKodu)
            {
                case "Satış1": // Id=2, Kemal Yıldırım  →  brüt=27.25, indirim=4.75, net=22.50, ödenen=15.00, kalan=7.50
                    // 2×6.50=13.00 − 2.00=11.00 | 1×11.25 − 2.50=8.75 | 2×1.50=3.00 − 0.25=2.75 → brüt 27.25, ind 4.75, net 22.50
                    EkleSiparisSatiri("Türk Kahvesi",  2,  6.50m, 2.00m, "", "12.12.2021");
                    EkleSiparisSatiri("Cheesecake",    1, 11.25m, 2.50m, "", "12.12.2021");
                    EkleSiparisSatiri("Su (0.5 lt)",   2,  1.50m, 0.25m, "", "12.12.2021");
                    _odemelerTablosu.Rows.Add("Nakit", 15.00m, "", "12.12.2021");
                    break;

                case "Satış5": // Id=3, Tutar=16.25, İndirim=2.00, Ödenen=14.25, Kalan=60.00
                    EkleSiparisSatiri("Americano",      2,  5.50m, 0.50m, "", "14.12.2021");
                    EkleSiparisSatiri("Tiramisu",       1,  7.25m, 1.50m, "", "14.12.2021");
                    _odemelerTablosu.Rows.Add("Kredi Kartı", 14.25m, "", "14.12.2021");
                    break;

                case "Satış3": // Id=4, Tutar=10.50, İndirim=0.00, Ödenen=10.50, Kalan=0.00
                    EkleSiparisSatiri("Latte",          1,  8.50m, 0.00m, "", "12.12.2021");
                    EkleSiparisSatiri("Su (0.5 lt)",    2,  1.00m, 0.00m, "", "12.12.2021");
                    _odemelerTablosu.Rows.Add("Nakit", 10.50m, "", "12.12.2021");
                    break;

                case "Satış2": // Id=5, Asya Demir, Tutar=32.75, İndirim=6.00, Ödenen=0.00, Kalan=26.75
                    EkleSiparisSatiri("Cappuccino",     2,  7.50m, 2.00m, "", "14.12.2021");
                    EkleSiparisSatiri("Waffle",         1, 13.75m, 2.50m, "", "14.12.2021");
                    EkleSiparisSatiri("Limonata",       1,  6.00m, 1.50m, "", "14.12.2021");
                    // Henüz ödeme yapılmamış
                    break;

                case "Satış6": // Id=6, Asya Demir, Tutar=68.75, İndirim=12.15, Ödenen=25.75, Kalan=30.85
                    EkleSiparisSatiri("Pizza Dilim",   3, 11.50m, 3.00m, "Deneme Satış-6", "17.12.2021");
                    EkleSiparisSatiri("Soğuk Kahve",   2,  8.50m, 2.15m, "",              "17.12.2021");
                    EkleSiparisSatiri("Cheesecake",    2, 12.75m, 4.00m, "",              "17.12.2021");
                    EkleSiparisSatiri("Limonata",      1,  6.00m, 3.00m, "",              "17.12.2021");
                    _odemelerTablosu.Rows.Add("Nakit", 25.75m, "", "17.12.2021");
                    break;

                case "Satış4": // Id=7, Tutar=19.50, İndirim=2.00, Ödenen=17.50, Kalan=0.00
                    EkleSiparisSatiri("Espresso",      3,  4.50m, 0.50m, "", "17.12.2021");
                    EkleSiparisSatiri("Brownie",       1,  7.00m, 1.50m, "", "17.12.2021");
                    _odemelerTablosu.Rows.Add("Kredi Kartı", 17.50m, "", "17.12.2021");
                    break;

                case "Satış7": // Id=8, Kemal Yıldırım, Tutar=24.50, İndirim=3.00, Ödenen=15.00, Kalan=6.50
                    EkleSiparisSatiri("Türk Kahvesi",  2,  6.50m, 1.00m, "Deneme Satış-7", "18.12.2021");
                    EkleSiparisSatiri("Sütlaç",        1,  8.50m, 1.50m, "",              "18.12.2021");
                    EkleSiparisSatiri("Su (0.5 lt)",   3,  1.00m, 0.50m, "",              "18.12.2021");
                    _odemelerTablosu.Rows.Add("Nakit", 15.00m, "", "18.12.2021");
                    break;

                default:
                    // Bilinmeyen satış kodu — boş başlat
                    break;
            }
        }

        private void EkleSiparisSatiri(string urun, int miktar, decimal birimFiyat,
                                       decimal indTutar, string aciklama, string tarih)
        {
            decimal tutar = (miktar * birimFiyat) - indTutar;
            _siparisTablosu.Rows.Add(urun, miktar, birimFiyat, indTutar, tutar, aciklama, tarih);
        }

        // =========================================================
        // TOPLAMLAR
        // =========================================================
        private void ToplanlariGuncelle()
        {
            decimal toplamTutar = 0, toplamInd = 0;
            foreach (DataRow row in _siparisTablosu.Rows)
            {
                toplamTutar += Convert.ToDecimal(row["Tutar"]);
                toplamInd   += Convert.ToDecimal(row["İndirim Tutarı"]);
            }

            decimal genelToplam = toplamTutar + toplamInd;
            decimal indliToplam = toplamTutar;
            decimal indOrani    = genelToplam > 0 ? (toplamInd / genelToplam * 100) : 0;

            // Ödenen = ödemeler tablosundan topla
            decimal odenen = 0;
            foreach (DataRow row in _odemelerTablosu.Rows)
                odenen += Convert.ToDecimal(row["Ödenen"]);

            decimal kalan = indliToplam - odenen;

            lblOdenen.Text      = "₺" + odenen.ToString("N2");
            lblKalan.Text       = "₺" + kalan.ToString("N2");
            lblIndToplamı.Text  = "₺" + toplamInd.ToString("N2");
            lblIndOrani.Text    = "%" + indOrani.ToString("N2");
            lblToplam.Text      = "₺" + genelToplam.ToString("N2");
            lblIndliToplam.Text = "₺" + indliToplam.ToString("N2");

            // Kalan sıfırsa yeşil (zaten default), borç varsa kırmızı arka plan
            // ForeColor'a dokunmuyoruz (Designer'da beyaz olarak ayarlı)
            lblKalan.BackColor = (kalan <= 0)
                ? System.Drawing.Color.FromArgb(40, 167, 69)    // yeşil — tamamı
                : System.Drawing.Color.FromArgb(220, 53, 69);   // kırmızı — borç var
        }

        private decimal HesaplaKalan()
        {
            decimal tutar = 0, ind = 0, odenen = 0;
            foreach (DataRow row in _siparisTablosu.Rows)
            {
                tutar += Convert.ToDecimal(row["Tutar"]);
                ind   += Convert.ToDecimal(row["İndirim Tutarı"]);
            }
            foreach (DataRow row in _odemelerTablosu.Rows)
                odenen += Convert.ToDecimal(row["Ödenen"]);

            return tutar - odenen;
        }

        // =========================================================
        // NAVİGASYON — Sidebar ikon butonları
        // =========================================================
        private void btnNavSiparisler_Click(object sender, EventArgs e)
        {
            panelSiparisler.Visible = true;
            panelOdemeler.Visible   = false;
            // Aktif buton görsel durumu
            btnNavSiparisler.BackColor             = System.Drawing.Color.FromArgb(219, 234, 255);
            btnNavSiparisler.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 120, 215);
            btnNavOdemeler.BackColor               = System.Drawing.Color.White;
            btnNavOdemeler.FlatAppearance.BorderColor   = System.Drawing.Color.LightGray;
        }

        private void btnNavOdemeler_Click(object sender, EventArgs e)
        {
            panelSiparisler.Visible = false;
            panelOdemeler.Visible   = true;
            // Aktif buton görsel durumu
            btnNavOdemeler.BackColor               = System.Drawing.Color.FromArgb(219, 234, 255);
            btnNavOdemeler.FlatAppearance.BorderColor   = System.Drawing.Color.FromArgb(0, 120, 215);
            btnNavSiparisler.BackColor             = System.Drawing.Color.White;
            btnNavSiparisler.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
        }

        // =========================================================
        // ÖDEME BUTONLARI
        // =========================================================
        private void btnNakit_Click(object sender, EventArgs e)
        {
            AcikOdemeFormu("Nakit Ödeme", "Nakit");
        }

        private void btnKrediKarti_Click(object sender, EventArgs e)
        {
            AcikOdemeFormu("Kredi Kartı ile Ödeme", "Kredi Kartı");
        }

        private void AcikOdemeFormu(string baslik, string odemeTuru)
        {
            // Kalan tutarı hesapla
            decimal tutar = 0, ind = 0, odenen = 0;
            foreach (DataRow row in _siparisTablosu.Rows)
            {
                tutar += Convert.ToDecimal(row["Tutar"]);
                ind   += Convert.ToDecimal(row["İndirim Tutarı"]);
            }
            foreach (DataRow row in _odemelerTablosu.Rows)
                odenen += Convert.ToDecimal(row["Ödenen"]);

            decimal kalan = tutar - odenen;

            using (var form = new OdemeForm(baslik, kalan))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    _odemelerTablosu.Rows.Add(
                        odemeTuru,
                        form.OdenenTutar,
                        form.Aciklama,
                        form.SelectedTarih);
                    ToplanlariGuncelle();
                }
            }
        }

        // =========================================================
        // SİPARİŞ BUTON OLAYLARI
        // =========================================================
        private void btnMusteriTemizle_Click(object sender, EventArgs e)
        {
            cmbMusteri.Text = "Müşteri Seçiniz";
        }

        private void btnSiparisEkle_Click(object sender, EventArgs e)
        {
            using (var form = new UrunSecimForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.SecilenUrun != null)
                {
                    var urun = form.SecilenUrun;
                    string ad   = urun["Ürün Adı"].ToString();
                    decimal fiy = Convert.ToDecimal(urun["Birim Fiyatı1"]);
                    EkleSiparisSatiri(ad, 1, fiy, 0m, "", DateTime.Now.ToShortDateString());
                    ToplanlariGuncelle();
                }
            }
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            _siparisTablosu.Rows.Add("", 1, 0m, 0m, 0m, "", DateTime.Now.ToShortDateString());
            ToplanlariGuncelle();

            int sonSatir = dataGridView.Rows.Count - 1;
            if (sonSatir >= 0)
            {
                dataGridView.ClearSelection();
                dataGridView.Rows[sonSatir].Selected = true;
                dataGridView.CurrentCell = dataGridView.Rows[sonSatir].Cells[1];
                dataGridView.BeginEdit(true);
            }
        }

        private void btnYenileListele_Click(object sender, EventArgs e)
        {
            ToplanlariGuncelle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sipariş kaydedildi.", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSonuclandır_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Sipariş sonuçlandırılsın mı?", "Onay",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;  // masayı yeşile çevirecek sinyal
                this.Close();
            }
        }



        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Sipariş grid — Sil butonuna tıklama
        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dataGridView.Columns[e.ColumnIndex].Name == "colSil")
            {
                if (MessageBox.Show("Bu satır silinsin mi?", "Sil",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _siparisTablosu.Rows.RemoveAt(e.RowIndex);
                    ToplanlariGuncelle();
                }
            }
        }

        // Ödemeler grid — Sil butonuna tıklama
        private void dataGridViewOdemeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dataGridViewOdemeler.Columns[e.ColumnIndex].Name == "colSilOdeme")
            {
                if (MessageBox.Show("Bu ödeme silinsin mi?", "Sil",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _odemelerTablosu.Rows.RemoveAt(e.RowIndex);
                    ToplanlariGuncelle();
                }
            }
        }
    }
}
