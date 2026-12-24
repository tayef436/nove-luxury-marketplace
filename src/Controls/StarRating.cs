using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Nove.Helpers;

namespace Nove.Controls
{
    /// <summary>Click-to-rate 1..5 stars.</summary>
    public class StarRating : Control
    {
        private int _value;
        private int _hover;
        public event EventHandler ValueChanged;

        public StarRating()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Size = new Size(190, 34); Cursor = Cursors.Hand;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Value { get { return _value; } set { _value = Math.Max(0, Math.Min(5, value)); Invalidate(); if (ValueChanged != null) ValueChanged(this, EventArgs.Empty); } }

        protected override void OnMouseMove(MouseEventArgs e) { _hover = Math.Min(5, e.X / 36 + 1); Invalidate(); base.OnMouseMove(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = 0; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseClick(MouseEventArgs e) { Value = Math.Min(5, e.X / 36 + 1); base.OnMouseClick(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Parent != null) e.Graphics.Clear(Parent.BackColor);
            int shown = _hover > 0 ? _hover : _value;
            using (var f = new Font("Segoe UI Symbol", 20f))
                for (int i = 0; i < 5; i++)
                    TextRenderer.DrawText(e.Graphics, i < shown ? "\u2605" : "\u2606", f, new Point(i * 36, 0), i < shown ? Theme.Gold : Theme.Border);
        }
    }
}
