using KeyEventLogger.Models;

namespace KeyEventLogger.Services
{
    /// <summary>Kayıtları kullanıcının seçtiği yerel bir .txt dosyasına yazar.</summary>
    public static class KayitDosyasi
    {
        /// <summary>
        /// Başlık satırları ve her kayıt için bir satır yazar. Dosya varsa üzerine yazılır.
        /// Hata (izin, disk dolu vb.) çağıran tarafa fırlatılır; form kullanıcıya gösterir.
        /// </summary>
        public static void TxtOlarakKaydet(IEnumerable<TusKaydi> kayitlar, string dosyaYolu)
        {
            List<TusKaydi> liste = kayitlar.ToList();

            using var yazici = new StreamWriter(dosyaYolu, append: false);
            yazici.WriteLine("YMH219 Key Event Logger — kayıt dosyası");
            yazici.WriteLine($"Oluşturulma : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            yazici.WriteLine($"Kayıt sayısı: {liste.Count}");
            yazici.WriteLine(new string('-', 60));
            foreach (TusKaydi kayit in liste)
            {
                yazici.WriteLine(kayit.ToString());
            }
        }
    }
}
