using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger
{
    /// <summary>
    /// Eğitsel tuş olayı kaydedici. KeyPreview = true olduğu için bu formun içindeki
    /// hangi kontrol odakta olursa olsun klavye olayları önce formun KeyDown / KeyPress /
    /// KeyUp metotlarına gelir. Başka uygulamaların tuşları HİÇBİR ŞEKİLDE yakalanmaz:
    /// Windows, klavye olaylarını yalnızca o an aktif olan pencereye gönderir.
    /// </summary>
    public partial class AnaForm : Form
    {
        private readonly TusKaydedici _kaydedici = new();
        private bool _pencereAktif;

        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            // Kaydedici olaylarına abone ol: veri değişince ekran güncellensin.
            _kaydedici.DurumDegisti += (_, _) => GostergeyiGuncelle();
            _kaydedici.KayitEklendi += Kaydedici_KayitEklendi;
            _kaydedici.Temizlendi += (_, _) => ListeyiYenidenDoldur();

            GostergeyiGuncelle();
            IstatistigiGuncelle();
            KayitSayisiniGuncelle();
        }

        // ---------------------------------------------------------------
        // Klavye olayları (yalnızca bu pencere aktifken gelir)
        // ---------------------------------------------------------------

        private void AnaForm_KeyDown(object sender, KeyEventArgs e)
        {
            _kaydedici.Ekle(TusKaydi.Olustur(OlayTuru.KeyDown, e));
        }

        private void AnaForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (chkKeyUp.Checked)
            {
                _kaydedici.Ekle(TusKaydi.Olustur(OlayTuru.KeyUp, e));
            }
        }

        /// <summary>
        /// KeyPress, basılan tuşun ürettiği karakteri verir (Türkçe klavyede 'ş', 'ğ' gibi).
        /// Bu karakteri son KeyDown kaydına ekleyip listedeki satırı yeniliyoruz.
        /// </summary>
        private void AnaForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            TusKaydi? guncellenen = _kaydedici.SonKaydaKarakterEkle(e.KeyChar);
            if (guncellenen == null) return;

            int sira = lstKayitlar.Items.IndexOf(guncellenen);
            if (sira >= 0)
            {
                lstKayitlar.Items[sira] = guncellenen;   // satırın metnini yeniden çizdir
            }
        }

        // ---------------------------------------------------------------
        // Pencere aktif / pasif
        // ---------------------------------------------------------------

        private void AnaForm_Activated(object sender, EventArgs e)
        {
            _pencereAktif = true;
            GostergeyiGuncelle();
            txtDeneme.Focus();
        }

        private void AnaForm_Deactivate(object sender, EventArgs e)
        {
            _pencereAktif = false;
            GostergeyiGuncelle();
        }

        // ---------------------------------------------------------------
        // Butonlar
        // ---------------------------------------------------------------

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            _kaydedici.Baslat();
            DurumYaz("Kayıt başlatıldı.");
            txtDeneme.Focus();   // butonda odak kalırsa Boşluk/Enter butona basar
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            _kaydedici.Durdur();
            DurumYaz("Kayıt durduruldu.");
            txtDeneme.Focus();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            _kaydedici.Temizle();
            txtDeneme.Clear();
            DurumYaz("Kayıtlar temizlendi.");
            txtDeneme.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (_kaydedici.Kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok. Önce Başlat'a basıp birkaç tuşa basın.",
                    "Key Event Logger", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDeneme.Focus();
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Kayıtları .txt olarak kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"tus-kayitlari-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    KayitDosyasi.TxtOlarakKaydet(_kaydedici.Kayitlar, dialog.FileName);
                    DurumYaz($"{_kaydedici.Kayitlar.Count} kayıt kaydedildi: {dialog.FileName}");
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    MessageBox.Show($"Dosya yazılamadı:\n{ex.Message}",
                        "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            txtDeneme.Focus();
        }

        private void chkKeyUp_CheckedChanged(object sender, EventArgs e)
        {
            txtDeneme.Focus();
        }

        // ---------------------------------------------------------------
        // Kaydedici olayları → ekran
        // ---------------------------------------------------------------

        private void Kaydedici_KayitEklendi(object? sender, TusKaydi kayit)
        {
            lstKayitlar.Items.Add(kayit);
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;   // en alta kaydır
            KayitSayisiniGuncelle();
            IstatistigiGuncelle();
        }

        private void ListeyiYenidenDoldur()
        {
            lstKayitlar.BeginUpdate();
            lstKayitlar.Items.Clear();
            foreach (TusKaydi kayit in _kaydedici.Kayitlar)
            {
                lstKayitlar.Items.Add(kayit);
            }
            lstKayitlar.EndUpdate();
            KayitSayisiniGuncelle();
            IstatistigiGuncelle();
        }

        // ---------------------------------------------------------------
        // Ekran güncelleme yardımcıları
        // ---------------------------------------------------------------

        /// <summary>Kayıt durumunu renk ve metinle açıkça gösterir.</summary>
        private void GostergeyiGuncelle()
        {
            if (!_kaydedici.KayitAcik)
            {
                lblGosterge.BackColor = Color.DimGray;
                lblGosterge.Text = "■  KAYIT KAPALI";
            }
            else if (_pencereAktif)
            {
                lblGosterge.BackColor = Color.FromArgb(200, 30, 30);
                lblGosterge.Text = "●  KAYIT AÇIK — tuşlar yakalanıyor";
            }
            else
            {
                lblGosterge.BackColor = Color.DarkOrange;
                lblGosterge.Text = "●  KAYIT AÇIK — pencere arka planda";
            }

            btnBaslat.Enabled = !_kaydedici.KayitAcik;
            btnDurdur.Enabled = _kaydedici.KayitAcik;
        }

        private void KayitSayisiniGuncelle()
        {
            lblKayitlar.Text = $"Kayıtlar ({lstKayitlar.Items.Count})\r\n" +
                               "saat · olay · tuş · karakter · değiştirici";
        }

        private void IstatistigiGuncelle()
        {
            lblToplam.Text = $"Toplam tuş basışı: {_kaydedici.ToplamBasis}";
            lstEnSik.BeginUpdate();
            lstEnSik.Items.Clear();
            foreach (var (tus, adet) in _kaydedici.EnSikKullanilanlar(5))
            {
                lstEnSik.Items.Add($"{tus,-12} {adet,4}");
            }
            lstEnSik.EndUpdate();
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = $"{DateTime.Now:HH:mm:ss}  {mesaj}";
        }
    }
}
