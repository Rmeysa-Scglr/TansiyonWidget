using Microsoft.Win32;

namespace TansiyonWidget
{
    /// <summary>
    /// Gerçek Windows kayıt defterine yazan uygulama.
    /// </summary>
    public class WindowsKayitDefteri : IKayitDefteri
    {
        public string Oku(string yol, string ad)
        {
            using (var anahtar = Registry.CurrentUser.OpenSubKey(yol, false))
                return anahtar?.GetValue(ad) as string;
        }

        public void Yaz(string yol, string ad, string deger)
        {
            using (var anahtar = Registry.CurrentUser.OpenSubKey(yol, true))
            {
                if (anahtar == null)
                    throw new System.InvalidOperationException(
                        "Kayıt defteri anahtarı açılamadı: " + yol);
                anahtar.SetValue(ad, deger, RegistryValueKind.String);
            }
        }

        public void Sil(string yol, string ad)
        {
            using (var anahtar = Registry.CurrentUser.OpenSubKey(yol, true))
                anahtar?.DeleteValue(ad, false);
        }
    }
}