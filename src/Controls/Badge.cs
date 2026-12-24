using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Nove.Helpers;

namespace Nove.Controls
{
    /// <summary>Small rounded label: role badge, status pill, name pill.</summary>
    public class Badge : Control
    {
        public Color Fill { get; set; }
        public Color TextColor { get; set; }

        /// <summary>Parameterless constructor so the Windows Forms Designer can create the control.</summary>
        public Badge() : this("", Theme.Gold, Color.White) { }

        public Badge(string text, Color fill, Color textColor)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Text = text; Fill = fill; TextColor = textColor;
            Font = Theme.BodyBold; Height = 24;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Parent != null) g.Clear(Parent.BackColor);
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = NoveButton.Rounded(rect, 5))
            using (var b = new SolidBrush(Fill)) g.FillPath(b, path);
            TextRenderer.DrawText(g, Text, Font, rect, TextColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
