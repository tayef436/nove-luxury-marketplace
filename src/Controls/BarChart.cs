using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Nove.Helpers;

namespace Nove.Controls
{
    /// <summary>Simple GDI+ bar chart: one or two series per category (Sales, and optionally Commission).</summary>
    public class BarChart : Control
    {
        private string[] _labels = new string[0];
        private decimal[] _a = new decimal[0];
        private decimal[] _b;

        public string ChartTitle { get; set; }
        public string SeriesAName { get; set; }
        public string SeriesBName { get; set; }

        public BarChart()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            ChartTitle = ""; SeriesAName = "Sales"; SeriesBName = "Commission";
            BackColor = Color.White;
        }

        public void SetData(string[] labels, decimal[] seriesA, decimal[] seriesB)
        {
            _labels = labels ?? new string[0];
            _a = seriesA ?? new decimal[0];
            _b = seriesB;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            using (var border = new Pen(Theme.Border)) g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
            TextRenderer.DrawText(g, ChartTitle, Theme.BodyBold, new Point(10, 6), Theme.Black);

            // legend (top right)
            int lx = Width - 12;
            if (_b != null) { lx -= TextRenderer.MeasureText(SeriesBName, Theme.Small).Width + 16; DrawLegend(g, lx, 10, Theme.Black, SeriesBName); lx -= 12; }
            lx -= TextRenderer.MeasureText(SeriesAName, Theme.Small).Width + 16;
            DrawLegend(g, lx, 10, Theme.Gold, SeriesAName);

            var plot = new Rectangle(54, 30, Math.Max(10, Width - 54 - 14), Math.Max(10, Height - 30 - 26));
            if (_labels.Length == 0)
            {
                TextRenderer.DrawText(g, "No sales to show yet", Theme.Body, plot, Theme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            decimal max = 0;
            foreach (decimal v in _a) if (v > max) max = v;
            if (_b != null) foreach (decimal v in _b) if (v > max) max = v;
            if (max <= 0) max = 1;
            decimal top = NiceMax(max);

            using (var grid = new Pen(Color.FromArgb(232, 228, 216)))
            {
                for (int i = 0; i <= 4; i++)
                {
                    int y = plot.Bottom - (int)(plot.Height * i / 4.0);
                    g.DrawLine(grid, plot.Left, y, plot.Right, y);
                    string t = Money.Short(top * i / 4m);
                    TextRenderer.DrawText(g, t, Theme.Small, new Rectangle(0, y - 8, plot.Left - 4, 16), Theme.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }

            int n = _labels.Length;
            float slot = plot.Width / (float)n;
            int series = _b == null ? 1 : 2;
            float barW = Math.Min(38f, slot * 0.7f / series);
            for (int i = 0; i < n; i++)
            {
                float cx = plot.Left + slot * i + slot / 2f;
                float start = cx - barW * series / 2f;
                DrawBar(g, plot, top, _a[i], start, barW, Theme.Gold, series == 1);
                if (_b != null) DrawBar(g, plot, top, _b[i], start + barW, barW, Theme.Black, false);
                TextRenderer.DrawText(g, _labels[i], Theme.Small, new Rectangle((int)(cx - slot / 2f), plot.Bottom + 3, (int)slot, 18), Theme.Text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
            }
        }

        private void DrawBar(Graphics g, Rectangle plot, decimal top, decimal value, float x, float w, Color color, bool label)
        {
            int h = (int)(plot.Height * (double)(value / top));
            if (value > 0 && h < 2) h = 2;
            var r = new RectangleF(x, plot.Bottom - h, w - 2, h);
            using (var b = new SolidBrush(color)) g.FillRectangle(b, r);
            if (label && value > 0)
                TextRenderer.DrawText(g, Money.Short(value), Theme.Small, new Rectangle((int)x - 14, (int)r.Top - 16, (int)w + 26, 15), Theme.Text, TextFormatFlags.HorizontalCenter);
        }

        private static void DrawLegend(Graphics g, int x, int y, Color c, string text)
        {
            using (var b = new SolidBrush(c)) g.FillRectangle(b, x, y + 3, 10, 10);
            TextRenderer.DrawText(g, text, Theme.Small, new Point(x + 13, y), Theme.Muted);
        }

        private static decimal NiceMax(decimal v)
        {
            double d = (double)v;
            double mag = Math.Pow(10, Math.Floor(Math.Log10(d)));
            double[] steps = { 1, 1.2, 1.5, 2, 2.5, 3, 4, 5, 6, 8, 10 };
            foreach (double s in steps) if (s * mag >= d) return (decimal)(s * mag);
            return (decimal)(10 * mag);
        }
    }
}
