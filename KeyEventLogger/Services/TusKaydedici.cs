using KeyEventLogger.Models;

namespace KeyEventLogger.Services
{
    /// <summary>
    /// Kayıt durumunu (açık/kapalı) ve kaydedilen olayların listesini yönetir.
    /// Klavyeyi kendisi dinlemez: form, KENDİ penceresinde oluşan olayları buraya verir.
    /// Kayıt kapalıyken gelen olaylar yok sayılır.
    /// </summary>
    public class TusKaydedici
    {
        private readonly List<TusKaydi> _kayitlar = new();

        public IReadOnlyList<TusKaydi> Kayitlar => _kayitlar;

        public bool KayitAcik { get; private set; }

        /// <summary>Kayıt açılıp kapandığında tetiklenir (gösterge güncellensin diye).</summary>
        public event EventHandler? DurumDegisti;

        /// <summary>Yeni kayıt eklendiğinde tetiklenir.</summary>
        public event EventHandler<TusKaydi>? KayitEklendi;

        /// <summary>Liste temizlendiğinde tetiklenir.</summary>
        public event EventHandler? Temizlendi;

        public void Baslat()
        {
            if (KayitAcik) return;
            KayitAcik = true;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        public void Durdur()
        {
            if (!KayitAcik) return;
            KayitAcik = false;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Kayıt açıksa olayı listeye ekler.</summary>
        /// <returns>Eklendiyse true, kayıt kapalı olduğu için yok sayıldıysa false.</returns>
        public bool Ekle(TusKaydi kayit)
        {
            if (!KayitAcik)
            {
                return false;
            }
            _kayitlar.Add(kayit);
            KayitEklendi?.Invoke(this, kayit);
            return true;
        }

        /// <summary>
        /// KeyPress ile gelen karakteri, karakteri henüz belli olmayan son KeyDown kaydına ekler.
        /// </summary>
        /// <returns>Karakter eklenen kayıt; uygun kayıt yoksa null.</returns>
        public TusKaydi? SonKaydaKarakterEkle(char karakter)
        {
            if (!KayitAcik) return null;

            TusKaydi? son = _kayitlar.LastOrDefault(k => k.Olay == OlayTuru.KeyDown);
            if (son == null || son.Karakter.HasValue)
            {
                return null;
            }
            son.Karakter = karakter;
            return son;
        }

        public void Temizle()
        {
            _kayitlar.Clear();
            Temizlendi?.Invoke(this, EventArgs.Empty);
        }

        // ---------------------------------------------------------------
        // İstatistik ve filtreleme
        // ---------------------------------------------------------------

        /// <summary>Toplam tuş basışı (KeyDown) sayısı.</summary>
        public int ToplamBasis => _kayitlar.Count(k => k.Olay == OlayTuru.KeyDown);

        /// <summary>En çok basılan tuşlar ve kaç kez basıldıkları, çoktan aza.</summary>
        public List<(string Tus, int Adet)> EnSikKullanilanlar(int kacTane)
        {
            return _kayitlar
                .Where(k => k.Olay == OlayTuru.KeyDown)
                .GroupBy(k => k.TusAdi)
                .Select(g => (Tus: g.Key, Adet: g.Count()))
                .OrderByDescending(x => x.Adet)
                .ThenBy(x => x.Tus)
                .Take(kacTane)
                .ToList();
        }

        /// <summary>Saat aralığına düşen kayıtlar (başlangıç ve bitiş dahil).</summary>
        public List<TusKaydi> Filtrele(DateTime baslangic, DateTime bitis)
        {
            return _kayitlar.Where(k => k.Zaman >= baslangic && k.Zaman <= bitis).ToList();
        }
    }
}
