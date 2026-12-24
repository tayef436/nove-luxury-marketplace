using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Nove.Helpers;

namespace Nove.Controls
{
    /// <summary>Dashboard card with a coloured bar on the left (title in small caps, big value below).</summary>
    public class KpiCard : Control
    {
        private string _value = "-";
        public Color Accent { get; set; }
        public string Caption { get; set; }

        /// <summary>Parameterless constructor so the Windows Forms Designer can create the control.</summary>
        public KpiCard() : this("", Theme.Gold) { }

        public KpiCard(string caption, Color accent)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Caption = caption; Accent = accent; Height = 58;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Value { get { return _value; } set { _value = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            using (var b = new SolidBrush(Accent)) g.FillRectangle(b, 0, 0, 5, Height);
            using (var p = new Pen(Theme.Border)) g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
            TextRenderer.DrawText(g, Caption.ToUpperInvariant(), Theme.Small, new Point(14, 6), Theme.Muted);
            TextRenderer.DrawText(g, _value, Theme.Kpi, new Point(12, 22), Theme.Black);
        }
    }
}
