using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TansiyonWidget
{
    /// <summary>
    /// Masaüstünde her zaman üstte duran ana widget penceresi.
    /// </summary>
    public class WidgetFormu : Form
    {
        // ---- Alan değişkenleri ----
        private readonly RiskHesaplayici _hesaplayici = new RiskHesaplayici();
        private readonly Timer _zamanlayici;
        private DateTime _oturmaBaslangici = DateTime.Now;
        private bool _uyariVerildi80;
        private bool _surukleniyor;
        private Point _suruklemeOfseti;

        private Label _baslikEtiketi, _riskEtiketi, _durumEtiketi, _sureEtiketi, _bilgiEtiketi;
        private RiskCubugu _riskCubugu;
        private Button _kucultButonu, _kapatButonu, _kalktimButonu, _ayarlarButonu;
        private NotifyIcon _tepsiIkonu;

        public WidgetFormu()
        {
            // Pencere görünümü
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ClientSize = new Size(340, 250);
            BackColor = Color.FromArgb(22, 24, 30);
            TopMost = true;
            ShowInTaskbar = false;
            DoubleBuffered = true;

            // Sağ-alt köşeye yerleştir
            var calismaAlani = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(calismaAlani.Right - Width - 24,
                                 calismaAlani.Bottom - Height - 24);

            ArayuzuKur();
            TepsiIkonunuKur();

            // Her saniye yenile
            _zamanlayici = new Timer { Interval = 1000 };
            _zamanlayici.Tick += (gonderen, olay) => WidgetiYenile();
            _zamanlayici.Start();

            WidgetiYenile();
        }

        // ==================== ARAYÜZ ====================
        private void ArayuzuKur()
        {
            // Başlık
            _baslikEtiketi = new Label
            {
                Text = "🩺  Tansiyon Risk Monitörü",
                ForeColor = Color.FromArgb(185, 205, 235),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(14, 10),
                BackColor = Color.Transparent
            };
            Controls.Add(_baslikEtiketi);

            // Küçült butonu
            _kucultButonu = BaslikButonuOlustur("—", ClientSize.Width - 72);
            _kucultButonu.Click += (gonderen, olay) => TepsiyeKucult();
            Controls.Add(_kucultButonu);

            // Kapat butonu
            _kapatButonu = BaslikButonuOlustur("✕", ClientSize.Width - 42);
            _kapatButonu.Click += (gonderen, olay) =>
            {
                _tepsiIkonu.Visible = false;
                Application.Exit();
            };
            Controls.Add(_kapatButonu);

            // Büyük risk yüzdesi
            _riskEtiketi = new Label
            {
                Text = "0%",
                ForeColor = Color.FromArgb(80, 205, 125),
                Font = new Font("Segoe UI", 42f, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(ClientSize.Width, 72),
                Location = new Point(0, 36),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            Controls.Add(_riskEtiketi);

            // Durum metni
            _durumEtiketi = new Label
            {
                ForeColor = Color.FromArgb(200, 210, 225),
                Font = new Font("Segoe UI", 9.5f),
                AutoSize = false,
                Size = new Size(ClientSize.Width - 20, 22),
                Location = new Point(10, 110),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            Controls.Add(_durumEtiketi);

            // Risk çubuğu
            _riskCubugu = new RiskCubugu
            {
                Location = new Point(20, 138),
                Size = new Size(ClientSize.Width - 40, 12)
            };
            Controls.Add(_riskCubugu);

            // Oturma süresi
            _sureEtiketi = new Label
            {
                ForeColor = Color.FromArgb(170, 185, 205),
                Font = new Font("Consolas", 9f),
                AutoSize = false,
                Size = new Size(ClientSize.Width - 20, 18),
                Location = new Point(10, 158),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            Controls.Add(_sureEtiketi);

            // Kişisel bilgi satırı
            _bilgiEtiketi = new Label
            {
                ForeColor = Color.FromArgb(130, 145, 165),
                Font = new Font("Consolas", 8.5f),
                AutoSize = false,
                Size = new Size(ClientSize.Width - 20, 16),
                Location = new Point(10, 176),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            Controls.Add(_bilgiEtiketi);

            // "Kalktım / Mola" butonu
            _kalktimButonu = new Button
            {
                Text = "✋  Kalktım / Mola",
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(45, 90, 145),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Size = new Size(160, 32),
                Location = new Point(20, ClientSize.Height - 46),
                Cursor = Cursors.Hand
            };
            _kalktimButonu.FlatAppearance.BorderSize = 0;
            _kalktimButonu.Click += (gonderen, olay) =>
            {
                _oturmaBaslangici = DateTime.Now;
                _uyariVerildi80 = false;
                WidgetiYenile();
            };
            Controls.Add(_kalktimButonu);

            // Ayarlar butonu
            _ayarlarButonu = new Button
            {
                Text = "⚙  Ayarlar",
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(50, 55, 68),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Size = new Size(120, 32),
                Location = new Point(ClientSize.Width - 140, ClientSize.Height - 46),
                Cursor = Cursors.Hand
            };
            _ayarlarButonu.FlatAppearance.BorderSize = 0;
            _ayarlarButonu.Click += (gonderen, olay) => AyarlariAc();
            Controls.Add(_ayarlarButonu);
        }

        private Button BaslikButonuOlustur(string metin, int xKonum)
        {
            var buton = new Button
            {
                Text = metin,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(180, 190, 210),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Size = new Size(26, 24),
                Location = new Point(xKonum, 6),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            buton.FlatAppearance.BorderSize = 0;
            buton.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 66, 82);
            return buton;
        }

        // ==================== TEPsİ İKONU ====================
        private void TepsiIkonunuKur()
        {
            _tepsiIkonu = new NotifyIcon
            {
                Icon = SystemIcons.Information,
                Visible = true,
                Text = "Tansiyon Risk Monitörü"
            };

            var menu = new ContextMenuStrip();
            menu.Items.Add("Göster", null, (gonderen, olay) =>
            {
                Show();
                Activate();
            });
            menu.Items.Add("Ayarlar", null, (gonderen, olay) => AyarlariAc());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Çıkış", null, (gonderen, olay) =>
            {
                _tepsiIkonu.Visible = false;
                Application.Exit();
            });

            _tepsiIkonu.ContextMenuStrip = menu;
            _tepsiIkonu.DoubleClick += (gonderen, olay) =>
            {
                Show();
                Activate();
            };
        }

        private void TepsiyeKucult()
        {
            Hide();
            _tepsiIkonu.ShowBalloonTip(2000, "Arka planda çalışıyor",
                "Widget arka planda izlemeye devam ediyor.",
                ToolTipIcon.Info);
        }

        // ==================== ANA GÜNCELLEME ====================
        private void WidgetiYenile()
        {
            double gecenDakika = (DateTime.Now - _oturmaBaslangici).TotalMinutes;
            _hesaplayici.OturmaDakika = gecenDakika;

            double risk = _hesaplayici.RiskYuzdesi;

            // Etiketleri güncelle
            _riskEtiketi.Text = $"{risk:0}%";
            _durumEtiketi.Text = _hesaplayici.DurumMesaji;
            _sureEtiketi.Text = $"⏱  Oturma:  {(int)gecenDakika / 60:00}:{(int)gecenDakika % 60:00}";
            _bilgiEtiketi.Text = $"VKİ {_hesaplayici.VucutKitleIndeksi:0.0}  •  " +
                                 $"Yaş {_hesaplayici.Yas:0}  •  " +
                                 $"Uyku {_hesaplayici.UykuSaat:0.0} sa";

            // Riske göre renk seç
            Color renk = risk < 40 ? Color.FromArgb(80, 205, 125)
                        : risk < 60 ? Color.FromArgb(240, 195, 70)
                        : risk < 80 ? Color.FromArgb(240, 140, 60)
                        : Color.FromArgb(235, 75, 75);

            _riskEtiketi.ForeColor = renk;
            _riskCubugu.CubukRengi = renk;
            _riskCubugu.Deger = (int)Math.Round(risk);

            // %80 üstü kritik uyarı (bir kere göster)
            if (risk >= 80 && !_uyariVerildi80)
            {
                _uyariVerildi80 = true;
                _tepsiIkonu.ShowBalloonTip(9000,
                    "⚠ Yüksek Ortostatik Hipotansiyon Riski",
                    "Şu an aniden ayağa kalkarsanız tansiyonunuz tehlikeli " +
                    "seviyede düşebilir. Kalkmadan önce bacak kaslarınızı " +
                    "30 saniye hareket ettirin.",
                    ToolTipIcon.Warning);
            }
            else if (risk < 70)
            {
                _uyariVerildi80 = false;
            }
        }

        private void AyarlariAc()
        {
            using (var form = new AyarlarFormu(_hesaplayici))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    _hesaplayici.Yas = form.Yas;
                    _hesaplayici.BoySantimetre = form.BoySantimetre;
                    _hesaplayici.KiloKg = form.KiloKg;
                    _hesaplayici.UykuSaat = form.UykuSaat;
                    WidgetiYenile();
                }
            }
        }

        // ==================== SÜRÜKLEME ====================
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _surukleniyor = true;
                _suruklemeOfseti = e.Location;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_surukleniyor)
                Location = new Point(
                    Location.X + e.X - _suruklemeOfseti.X,
                    Location.Y + e.Y - _suruklemeOfseti.Y);
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _surukleniyor = false;
            base.OnMouseUp(e);
        }

        // ==================== YUVARLAK KÖŞE ====================
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            using (var yol = YuvarlatilmisDikdortgen(
                new Rectangle(0, 0, Width, Height), 16))
                Region = new Region(yol);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var kalem = new Pen(Color.FromArgb(58, 68, 88), 1.5f))
            using (var yol = YuvarlatilmisDikdortgen(
                new Rectangle(0, 0, Width - 1, Height - 1), 16))
                e.Graphics.DrawPath(kalem, yol);
        }

        private static GraphicsPath YuvarlatilmisDikdortgen(Rectangle kutu, int yaricap)
        {
            var yol = new GraphicsPath();
            yol.AddArc(kutu.X, kutu.Y, yaricap * 2, yaricap * 2, 180, 90);
            yol.AddArc(kutu.Right - yaricap * 2, kutu.Y, yaricap * 2, yaricap * 2, 270, 90);
            yol.AddArc(kutu.Right - yaricap * 2, kutu.Bottom - yaricap * 2,
                       yaricap * 2, yaricap * 2, 0, 90);
            yol.AddArc(kutu.X, kutu.Bottom - yaricap * 2,
                       yaricap * 2, yaricap * 2, 90, 90);
            yol.CloseFigure();
            return yol;
        }
    }
}