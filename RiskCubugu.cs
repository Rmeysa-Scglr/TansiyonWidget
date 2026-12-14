using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TansiyonWidget
{
    /// <summary>
    /// Yuvarlatılmış köşeli özel risk çubuğu (progress bar).
    /// </summary>
    public class RiskCubugu : Control
    {
        private int _deger;
        public int Deger
        {
            get => _deger;
            set { _deger = value; Invalidate(); }
        }

        public Color CubukRengi { get; set; } = Color.FromArgb(80, 205, 125);

        public RiskCubugu()
        {
            DoubleBuffered = true;
            Height = 12;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var grafik = e.Graphics;
            grafik.SmoothingMode = SmoothingMode.AntiAlias;

            var arkaPlan = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var firca = new SolidBrush(Color.FromArgb(45, 50, 62)))
            using (var yol = YuvarlatilmisYol(arkaPlan, Height / 2))
                grafik.FillPath(firca, yol);

            int doluGenislik = (int)((Width - 1) * (_deger / 100.0));
            if (doluGenislik > 4)
            {
                var onPlan = new Rectangle(0, 0, doluGenislik, Height - 1);
                using (var firca = new SolidBrush(CubukRengi))
                using (var yol = YuvarlatilmisYol(onPlan, Height / 2))
                    grafik.FillPath(firca, yol);
            }
        }

        private static GraphicsPath YuvarlatilmisYol(Rectangle dikdortgen, int yaricap)
        {
            var yol = new GraphicsPath();
            int cap = yaricap * 2;
            yol.AddArc(dikdortgen.X, dikdortgen.Y, cap, cap, 180, 90);
            yol.AddArc(dikdortgen.Right - cap, dikdortgen.Y, cap, cap, 270, 90);
            yol.AddArc(dikdortgen.Right - cap, dikdortgen.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(dikdortgen.X, dikdortgen.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }
    }
}