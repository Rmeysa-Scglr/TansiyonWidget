using System;

namespace TansiyonWidget
{
    /// <summary>
    /// Kişinin yaş, boy, kilo, uyku ve oturma süresine göre
    /// ortostatik hipotansiyon riskini hesaplayan sınıf.
    /// </summary>
    public class RiskHesaplayici
    {
        // Kullanıcı bilgileri (varsayılan değerler)
        public double Yas { get; set; } = 30;
        public double BoySantimetre { get; set; } = 175;
        public double KiloKg { get; set; } = 75;
        public double UykuSaat { get; set; } = 7;

        // Anlık oturma süresi (dakika)
        public double OturmaDakika { get; set; } = 0;

        /// <summary>Vücut Kitle İndeksi (BMI)</summary>
        public double VucutKitleIndeksi =>
            KiloKg / Math.Pow(BoySantimetre / 100.0, 2);

        /// <summary>Kanın bacaklarda göllenme katsayısı (0.0 – ~2.0)</summary>
        public double GollenmeKatsayisi
        {
            get
            {
                // Oturma faktörü: 180 dakika = 1.0 (3 saat)
                double oturmaFaktor = Math.Min(OturmaDakika / 180.0, 1.6);

                // BMI faktörü
                double vkiFaktor;
                if (VucutKitleIndeksi < 18.5) vkiFaktor = 0.85;
                else if (VucutKitleIndeksi < 25) vkiFaktor = 1.00;
                else if (VucutKitleIndeksi < 30) vkiFaktor = 1.15;
                else vkiFaktor = 1.30;

                // Yaş faktörü: 40 sonrası her yıl %0.6 artış
                double yasFaktor = 1.0 + Math.Max(0, Yas - 40) * 0.006;

                // Uyku faktörü
                double uykuFaktor = UykuSaat < 6 ? 1.20
                                   : UykuSaat > 8 ? 0.90
                                   : 1.00;

                return oturmaFaktor * vkiFaktor * yasFaktor * uykuFaktor;
            }
        }

        /// <summary>0–100 arası risk yüzdesi</summary>
        public double RiskYuzdesi
        {
            get
            {
                double risk = GollenmeKatsayisi * 80.0;
                return Math.Max(0, Math.Min(100, risk));
            }
        }

        /// <summary>Kullanıcıya gösterilecek kısa durum metni</summary>
        public string DurumMesaji
        {
            get
            {
                double risk = RiskYuzdesi;
                if (risk < 40) return "✔ Düşük risk — durum iyi";
                if (risk < 60) return "• Orta risk — hafif hareket iyi olur";
                if (risk < 80) return "⚠ Yüksek risk — mola verin";
                return "🚨 TEHLİKE! Aniden ayağa kalkmayın";
            }
        }
    }
}