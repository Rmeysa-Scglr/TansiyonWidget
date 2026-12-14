using System;
using System.Reflection;

namespace TansiyonWidget
{
    /// <summary>
    /// Uygulamanın Windows başlangıcında otomatik çalışmasını
    /// Registry (Kayıt Defteri) üzerinden yöneten sınıf.
    /// </summary>
    public class OtomatikBaslatma
    {
        private const string KayitYolu =
            @"Software\Microsoft\Windows\CurrentVersion\Run";

        private const string DegerAdi = "TansiyonWidget";

        private readonly IKayitDefteri _kayit;
        private readonly string _uygulamaYolu;

        /// <summary>Varsayılan kurucu — gerçek Windows kayıt defterini kullanır.</summary>
        public OtomatikBaslatma()
            : this(new WindowsKayitDefteri(), VarsayilanUygulamaYolu())
        {
        }

        /// <summary>Test için enjekte edilebilir kurucu.</summary>
        public OtomatikBaslatma(IKayitDefteri kayit, string uygulamaYolu)
        {
            _kayit = kayit;
            _uygulamaYolu = uygulamaYolu;
        }

        private static string VarsayilanUygulamaYolu()
        {
            string yol = Assembly.GetExecutingAssembly().Location;
            if (yol.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                yol = yol.Substring(0, yol.Length - 4) + ".exe";
            return yol;
        }

        public bool AktifMi()
        {
            try
            {
                var deger = _kayit.Oku(KayitYolu, DegerAdi);
                if (string.IsNullOrEmpty(deger)) return false;

                string beklenen = $"\"{_uygulamaYolu}\"";
                return deger.Trim().Equals(beklenen, StringComparison.OrdinalIgnoreCase)
                    || deger.Trim().Equals(_uygulamaYolu, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public bool Ac()
        {
            try
            {
                _kayit.Yaz(KayitYolu, DegerAdi, $"\"{_uygulamaYolu}\"");
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Kapat()
        {
            try
            {
                _kayit.Sil(KayitYolu, DegerAdi);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Ayarla(bool aktifOlsun)
        {
            return aktifOlsun ? Ac() : Kapat();
        }
    }
}