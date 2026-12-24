using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.Dialogs
{
    /// <summary>Small modal dialog that asks for one number (base of the Restock dialog; also used for the commission rate).</summary>
    public partial class NumberPromptDialog : Form
    {
        public decimal Value { get { return numValue.Value; } }

        public NumberPromptDialog(string title, string heading, string prompt, decimal min, decimal max, decimal start, int decimals)
        {
            InitializeComponent();
            Text = title;
            lblHeading.Text = heading;
            lblPrompt.Text = prompt;
            numValue.Minimum = min; numValue.Maximum = max; numValue.DecimalPlaces = decimals; numValue.Value = Math.Max(min, Math.Min(max, start));
            Shown += (s, e) => { numValue.Select(0, numValue.Text.Length); };
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    public class RestockDialog : NumberPromptDialog
    {
        public RestockDialog(string productName, int currentStock)
            : base("Restock", "Restock product", productName + "  (in stock: " + currentStock + ")\nHow many units are you adding?", 1, 100000, 10, 0) { }

        public int Quantity { get { return (int)Value; } }
    }
}