namespace KeyEventLogger.Models
{
    /// <summary>Kaydedilen klavye olayının türü.</summary>
    public enum OlayTuru
    {
        KeyDown,   // tuşa basıldı
        KeyUp      // tuş bırakıldı
    }

    /// <summary>
    /// Tek bir klavye olayının kaydı: ne zaman, hangi tuş, hangi olay,
    /// hangi değiştirici tuşlarla (Ctrl/Shift/Alt) ve varsa üretilen karakter.
    /// </summary>
    public class TusKaydi
    {
        public DateTime Zaman { get; }
        public OlayTuru Olay { get; }
        public Keys Tus { get; }
        public bool Ctrl { get; }
        public bool Shift { get; }
        public bool Alt { get; }

        /// <summary>
        /// KeyPress olayından gelen karakter (ör. 'ş', 'A', '?'). KeyDown tuşun
        /// fiziksel adını verir (OemSemicolon gibi); hangi harfin yazıldığını KeyPress söyler.
        /// </summary>
        public char? Karakter { get; set; }

        public TusKaydi(DateTime zaman, OlayTuru olay, Keys tus, bool ctrl, bool shift, bool alt)
        {
            Zaman = zaman;
            Olay = olay;
            Tus = tus;
            Ctrl = ctrl;
            Shift = shift;
            Alt = alt;
        }

        /// <summary>KeyEventArgs'tan kayıt oluşturan yardımcı (fabrika) metot.</summary>
        public static TusKaydi Olustur(OlayTuru olay, KeyEventArgs e)
        {
            return new TusKaydi(DateTime.Now, olay, e.KeyCode, e.Control, e.Shift, e.Alt);
        }

        /// <summary>Tuşun okunur adı: "A", "Enter", "Boşluk", "Sol ok"...</summary>
        public string TusAdi => Tus switch
        {
            Keys.Space => "Boşluk",
            Keys.Enter => "Enter",
            Keys.Back => "Backspace",
            Keys.Left => "Sol ok",
            Keys.Right => "Sağ ok",
            Keys.Up => "Yukarı ok",
            Keys.Down => "Aşağı ok",
            Keys.ShiftKey => "Shift",
            Keys.ControlKey => "Ctrl",
            Keys.Menu => "Alt",
            Keys.Capital => "Caps Lock",
            >= Keys.D0 and <= Keys.D9 => ((int)(Tus - Keys.D0)).ToString(),
            _ => Tus.ToString()
        };

        /// <summary>"Ctrl+Shift" gibi; değiştirici yoksa boş.</summary>
        public string Degistiriciler
        {
            get
            {
                var parcalar = new List<string>();
                if (Ctrl && Tus != Keys.ControlKey) parcalar.Add("Ctrl");
                if (Shift && Tus != Keys.ShiftKey) parcalar.Add("Shift");
                if (Alt && Tus != Keys.Menu) parcalar.Add("Alt");
                return string.Join("+", parcalar);
            }
        }

        /// <summary>ListBox ve .txt dosyasında kullanılan tek satırlık biçim.</summary>
        public override string ToString()
        {
            string karakter = Karakter.HasValue && !char.IsControl(Karakter.Value)
                ? $"'{Karakter.Value}'"
                : "";
            string degistirici = Degistiriciler.Length > 0 ? $"[{Degistiriciler}]" : "";
            return $"{Zaman:HH:mm:ss.fff}  {Olay,-7}  {TusAdi,-12} {karakter,-5} {degistirici}".TrimEnd();
        }
    }
}
