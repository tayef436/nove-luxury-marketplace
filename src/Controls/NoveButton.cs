using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Nove.Helpers;

namespace Nove.Controls
{
    public enum ButtonStyle { Gold, Black, Outline, Danger }

    /// <summary>Rounded owner-drawn button (the look of the mock-ups).</summary>
    public class NoveButton : Button
    {
        private ButtonStyle _style = ButtonStyle.Gold;
        private bool _hover, _down;

        public NoveButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = Theme.BodyBold;
            Cursor = Cursors.Hand;
            Height = 28;
            TabStop = true;
        }

        public ButtonStyle Style { get { return _style; } set { _style = value; Invalidate(); } }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Parent != null) g.Clear(Parent.BackColor);

            Color fill, border, text;
            switch (_style)
            {
                case ButtonStyle.Black: fill = _hover ? Theme.BlackSoft : Theme.Black; border = fill; text = Color.White; break;
                case ButtonStyle.Outline: fill = _hover ? Theme.HeadingFill : Color.White; border = Theme.Border; text = Theme.Text; break;
                case ButtonStyle.Danger: fill = _hover ? ControlPaint.Light(Theme.Red, 0.15f) : Theme.Red; border = fill; text = Color.White; break;
                default: fill = _hover ? Theme.GoldLight : Theme.Gold; border = fill; text = Theme.Black; break;
            }
            if (_down) fill = ControlPaint.Dark(fill, 0.08f);
            if (!Enabled) { fill = Color.FromArgb(225, 222, 214); border = fill; text = Color.FromArgb(140, 140, 140); }

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Rounded(rect, 6))
            using (var b = new SolidBrush(fill))
            using (var p = new Pen(border))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }
            TextRenderer.DrawText(g, Text, Font, rect, text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            if (Focused && ShowFocusCues)
            {
                var f = Rectangle.Inflate(rect, -3, -3);
                ControlPaint.DrawFocusRectangle(g, f);
            }
        }

        internal static GraphicsPath Rounded(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
