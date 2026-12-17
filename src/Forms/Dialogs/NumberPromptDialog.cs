using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.Dialogs
{
    /// <summary>Small modal dialog that asks for one number (base of the Restock dialog; also used for the commission rate).</summary>
    public class NumberPromptDialog : Form
    {
        private readonly NumericUpDown _num = new NumericUpDown();
        public decimal Value { get { return _num.Value; } }

        public NumberPromptDialog(string title, string heading, string prompt, decimal min, decimal max, decimal start, int decimals)
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(360, 190);
            BackColor = Color.White; Font = Theme.Body;

            Ui.Label(this, heading, 20, 16, 320, Theme.Heading);
            Ui.Label(this, prompt, 20, 52, 320, Theme.Body, Theme.Muted);
            _num.Left = 20; _num.Top = 82; _num.Width = 320; _num.Font = Theme.Body;
            _num.Minimum = min; _num.Maximum = max; _num.DecimalPlaces = decimals; _num.Value = Math.Max(min, Math.Min(max, start));
            Controls.Add(_num);

            var ok = Ui.Button(this, "OK", 150, 135, 90, ButtonStyle.Gold, null);
            ok.DialogResult = DialogResult.OK;
            var cancel = Ui.Button(this, "Cancel", 250, 135, 90, ButtonStyle.Outline, null);
            cancel.DialogResult = DialogResult.Cancel;
            AcceptButton = ok; CancelButton = cancel;
            Shown += (s, e) => { _num.Select(0, _num.Text.Length); };
        }
    }

    public class RestockDialog : NumberPromptDialog
    {
        public RestockDialog(string productName, int currentStock)
            : base("Restock", "Restock product", productName + "  (in stock: " + currentStock + ")\nHow many units are you adding?", 1, 100000, 10, 0) { }

        public int Quantity { get { return (int)Value; } }
    }
}
