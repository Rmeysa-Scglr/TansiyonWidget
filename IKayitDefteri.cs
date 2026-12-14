namespace TansiyonWidget
{
    /// <summary>
    /// Kayıt defteri (Registry) erişimini soyutlar.
    /// Test sırasında sahte bir uygulama verilebilir.
    /// </summary>
    public interface IKayitDefteri
    {
        string Oku(string yol, string ad);
        void Yaz(string yol, string ad, string deger);
        void Sil(string yol, string ad);
    }
}