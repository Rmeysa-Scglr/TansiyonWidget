using System.Drawing;
using System.Windows.Forms;

namespace TansiyonWidget
{
    /// <summary>
    /// Kullanıcının yaş, boy, kilo ve uyku bilgilerini
    /// ve otomatik başlatma tercihini girdiği form.
    /// </summary>
    public class AyarlarFormu : Form
    {
        // Dışarıya açılan değerler
        public double Yas, BoySantimetre, KiloKg, UykuSaat;
        public bool OtomatikBaslatmaAktif;

        private NumericUpDown _sayiYas, _sayiBoy, _sayiKilo, _sayiUyku;
        private CheckBox _onayOtomatikBaslatma;
        private readonly OtomatikBaslatma _otomatikBaslatma = new OtomatikBaslatma();

        public AyarlarFormu(RiskHesaplayici hesaplayici)
        {
            Yas = hesaplayici.Yas;
            BoySantimetre = hesaplayici.BoySantimetre;
            KiloKg = hesaplayici.KiloKg;
            UykuSaat = hesaplayici.UykuSaat;
            OtomatikBaslatmaAktif = _otomatikBaslatma.AktifMi();

            Text = "Kişisel Bilgiler";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(300, 320);   // Yükseklik 260 → 320
            BackColor = Color.FromArgb(28, 30, 38);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);
            MaximizeBox = false;
            MinimizeBox = false;

            int yKonum = 18;
            _sayiYas = SatirEkle("Yaş", Yas, 1, 120, ref yKonum);
            _sayiBoy = SatirEkle("Boy (cm)", BoySantimetre, 80, 230, ref yKonum);
            _sayiKilo = SatirEkle("Kilo (kg)", KiloKg, 25, 250, ref yKonum);
            _sayiUyku = SatirEkle("Uyku (saat)", UykuSaat, 0, 16, ref yKonum, 0.5m);

            // ---- Otomatik Başlatma Onay Kutusu ----
            _onayOtomatikBaslatma = new CheckBox
            {
                Text = "🚀  Windows açıldığında otomatik başlat",
                ForeColor = Color.FromArgb(200, 215, 235),
                Font = new Font("Segoe UI", 9.5f),
                AutoSize = false,
                Size = new Size(ClientSize.Width - 40, 28),
                Location = new Point(20, yKonum + 5),
                Checked = OtomatikBaslatmaAktif,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat
            };
            Controls.Add(_onayOtomatikBaslatma);

            // Bilgilendirme metni
            var bilgiMetni = new Label
            {
                Text = "Kayıt defterine (HKCU\\...\\Run) kısayol eklenir.\n" +
                       "Yönetici izni gerekmez.",
                ForeColor = Color.FromArgb(130, 145, 165),
                Font = new Font("Segoe UI", 8f),
                AutoSize = false,
                Size = new Size(ClientSize.Width - 40, 32),
                Location = new Point(38, yKonum + 32),
                BackColor = Color.Transparent
            };
            Controls.Add(bilgiMetni);

            // ---- Kaydet Butonu ----
            var kaydetButonu = new Button
            {
                Text = "Kaydet",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 110, 180),
                ForeColor = Color.White,
                Size = new Size(120, 32),
                Location = new Point(28, ClientSize.Height - 50)
            };
            kaydetButonu.FlatAppearance.BorderSize = 0;
            kaydetButonu.Click += (gonderen, olay) =>
            {
                Yas = (double)_sayiYas.Value;
                BoySantimetre = (double)_sayiBoy.Value;
                KiloKg = (double)_sayiKilo.Value;
                UykuSaat = (double)_sayiUyku.Value;

                // Otomatik başlatma değiştiyse uygula
                bool yeniDurum = _onayOtomatikBaslatma.Checked;
                if (yeniDurum != _otomatikBaslatma.AktifMi())
                {
                    if (_otomatikBaslatma.Ayarla(yeniDurum))
                    {
                        OtomatikBaslatmaAktif = yeniDurum;
                    }
                    else
                    {
                        // Başarısızsa kullanıcıya haber ver
                        MessageBox.Show(
                            "Otomatik başlatma ayarı değiştirilemedi.",
                            "Uyarı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        OtomatikBaslatmaAktif = _otomatikBaslatma.AktifMi();
                    }
                }
            };
            kaydetButonu.DialogResult = DialogResult.OK;
            Controls.Add(kaydetButonu);

            // ---- İptal Butonu ----
            var iptalButonu = new Button
            {
                Text = "İptal",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 65, 78),
                ForeColor = Color.White,
                Size = new Size(120, 32),
                Location = new Point(154, ClientSize.Height - 50),
                DialogResult = DialogResult.Cancel
            };
            iptalButonu.FlatAppearance.BorderSize = 0;
            Controls.Add(iptalButonu);

            AcceptButton = kaydetButonu;
            CancelButton = iptalButonu;
        }

        private NumericUpDown SatirEkle(string etiket,
                                        double deger,
                                        decimal altSinir,
                                        decimal ustSinir,
                                        ref int yKonum,
                                        decimal adim = 1m)
        {
            var etiketKontrolu = new Label
            {
                Text = etiket,
                ForeColor = Color.FromArgb(190, 200, 220),
                Location = new Point(20, yKonum + 3),
                AutoSize = true
            };
            Controls.Add(etiketKontrolu);

            var sayiKutusu = new NumericUpDown
            {
                Minimum = altSinir,
                Maximum = ustSinir,
                Value = (decimal)deger,
                DecimalPlaces = adim < 1 ? 1 : 0,
                Increment = adim,
                Location = new Point(170, yKonum),
                Width = 110,
                BackColor = Color.FromArgb(45, 48, 58),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(sayiKutusu);
            yKonum += 45;
            return sayiKutusu;
        }
    }
}