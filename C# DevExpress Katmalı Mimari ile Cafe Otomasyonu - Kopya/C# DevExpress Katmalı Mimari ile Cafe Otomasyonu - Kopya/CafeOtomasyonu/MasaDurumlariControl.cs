using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CafeOtomasyonu
{
    public partial class MasaDurumlariControl : UserControl
    {
        // Her masanın durumunu tutan sözlük: masaAdı → açık mı?
        private readonly Dictionary<string, bool> _masaDurumlari = new Dictionary<string, bool>();

        private string _seciliMasaAdi = null;
        private Button _seciliBtn     = null;

        // Renk sabitleri
        private static readonly Color RenkBos    = Color.FromArgb(40, 167, 69);   // yeşil
        private static readonly Color RenkDolu   = Color.FromArgb(220, 53, 69);   // kırmızı
        private static readonly Color RenkSecili = Color.Yellow;

        public MasaDurumlariControl()
        {
            InitializeComponent();
            MasalariYukle();
        }

        // =========================================================
        // MASALARI YÜKLE — hepsi baştan yeşil (boş)
        // =========================================================
        private void MasalariYukle()
        {
            panelMasalar.Controls.Clear();
            _seciliMasaAdi = null;
            _seciliBtn     = null;

            // Masa listesi — 10 masa (kolayca artırılabilir)
            var masaAdlari = new[]
            {
                "Masa-1", "Masa-2", "Masa-3", "Masa-4", "Masa-5",
                "Masa-6", "Masa-7", "Masa-8", "Masa-9", "Masa-10"
            };

            // Mevcut durumları koru, yeni masalar için boş (yeşil) ekle
            foreach (var ad in masaAdlari)
            {
                if (!_masaDurumlari.ContainsKey(ad))
                    _masaDurumlari[ad] = false; // false = boş (yeşil)
            }

            int x = 8, y = 8;
            int genislik = 80, yukseklik = 60, aralik = 8;
            int siraSayac = 0;
            int satiraGecSayisi = 10; // her satırda kaç masa

            foreach (var ad in masaAdlari)
            {
                bool dolu = _masaDurumlari[ad];

                var btn = new Button
                {
                    Text      = ad,
                    Width     = genislik,
                    Height    = yukseklik,
                    Location  = new Point(x, y),
                    BackColor = dolu ? RenkDolu : RenkBos,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Cursor    = Cursors.Hand,
                    Tag       = ad
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += BtnMasa_Click;

                panelMasalar.Controls.Add(btn);

                siraSayac++;
                if (siraSayac % satiraGecSayisi == 0)
                {
                    x  = 8;
                    y += yukseklik + aralik;
                }
                else
                {
                    x += genislik + aralik;
                }
            }
        }

        // =========================================================
        // MASAYA TIKLANINCA — sadece seç (sarı çerçeve)
        // =========================================================
        private void BtnMasa_Click(object sender, EventArgs e)
        {
            if (!(sender is Button tiklanan)) return;

            // Önceki seçimi geri al
            if (_seciliBtn != null && _seciliBtn != tiklanan)
            {
                bool eskiDolu = _masaDurumlari.ContainsKey(_seciliBtn.Tag as string)
                                && _masaDurumlari[_seciliBtn.Tag as string];
                _seciliBtn.BackColor                  = eskiDolu ? RenkDolu : RenkBos;
                _seciliBtn.ForeColor                  = Color.White;
                _seciliBtn.FlatAppearance.BorderSize  = 0;
            }

            // Yeni seçim
            _seciliBtn     = tiklanan;
            _seciliMasaAdi = tiklanan.Tag as string;

            tiklanan.FlatAppearance.BorderSize  = 3;
            tiklanan.FlatAppearance.BorderColor = RenkSecili;
            tiklanan.ForeColor                  = RenkSecili;
        }

        // =========================================================
        // MASA AÇ — seçili masayı kırmızı yap (dolu)
        // =========================================================
        private void btnMasaAc_Click(object sender, EventArgs e)
        {
            if (!MasaSeciliMi()) return;

            bool zatenDolu = _masaDurumlari.ContainsKey(_seciliMasaAdi) && _masaDurumlari[_seciliMasaAdi];
            if (zatenDolu)
            {
                MessageBox.Show($"{_seciliMasaAdi} zaten açık (dolu).", "Bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Masayı dolu (kırmızı) yap
            _masaDurumlari[_seciliMasaAdi] = true;

            Button hedefBtn = _seciliBtn;
            _seciliBtn     = null;
            _seciliMasaAdi = null;

            hedefBtn.BackColor                  = RenkDolu;
            hedefBtn.ForeColor                  = Color.White;
            hedefBtn.FlatAppearance.BorderSize  = 0;
        }

        // =========================================================
        // SİPARİŞ — seçili masa için sipariş formu aç
        // =========================================================
        private void btnSiparis_Click(object sender, EventArgs e)
        {
            if (!MasaSeciliMi()) return;

            // Referansları sakla — form açıkken _seciliBtn değişebilir
            string masaAdi = _seciliMasaAdi;
            Button masaBtn = _seciliBtn;

            var form = new MasaSiparisleriForm(masaAdi);
            DialogResult sonuc = form.ShowDialog();

            // Sipariş sonuçlandırıldıysa → masa yeşile dönsün (boş)
            if (sonuc == DialogResult.OK)
            {
                _masaDurumlari[masaAdi]       = false;  // boş
                masaBtn.BackColor             = RenkBos;
                masaBtn.ForeColor             = Color.White;
                masaBtn.FlatAppearance.BorderSize = 0;

                // Seçili masa buysa seçimi de kaldır
                if (_seciliBtn == masaBtn)
                {
                    _seciliBtn     = null;
                    _seciliMasaAdi = null;
                }
            }
        }

        // =========================================================
        // REZERV ET
        // =========================================================
        private void btnRezervEt_Click(object sender, EventArgs e)
        {
            if (!MasaSeciliMi()) return;
            MessageBox.Show($"{_seciliMasaAdi} rezerve edildi.", "Rezervasyon",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =========================================================
        // YENİLE / LİSTELE
        // =========================================================
        private void btnYenileListele_Click(object sender, EventArgs e)
        {
            MasalariYukle();
        }

        // =========================================================
        // KAPAT
        // =========================================================
        private void btnKapat_Click(object sender, EventArgs e)
        {
            if (this.Parent is DevExpress.XtraTab.XtraTabPage tab)
            {
                var tabControl = tab.TabControl;
                tabControl.TabPages.Remove(tab);
            }
        }

        // =========================================================
        // YARDIMCI
        // =========================================================
        private bool MasaSeciliMi()
        {
            if (string.IsNullOrEmpty(_seciliMasaAdi))
            {
                MessageBox.Show("Lütfen önce bir masa seçiniz.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void panelSolButonlar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
