using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.Dialogs
{
    /// <summary>
    /// DEMO payment gateway: shows what a real redirect page would show and waits for "Confirm".
    /// No money moves and nothing is sent anywhere - it only simulates the step so the checkout flow feels complete.
    /// </summary>
    public class PaymentGatewayDialog : Form
    {
        private readonly NoveButton _confirm, _cancel;
        private readonly ProgressBar _bar = new ProgressBar();
        private readonly Timer _timer = new Timer { Interval = 40 };
        private readonly Label _status;

        public PaymentGatewayDialog(string method, decimal amount, string maskedAccount)
        {
            Text = method + " - secure payment (demo)";
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(380, 270); BackColor = Color.White; Font = Theme.Body;

            var head = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Theme.Black };
            head.Controls.Add(new Label { Text = method + " Payment Gateway", ForeColor = Theme.Gold, Font = Theme.Heading, Left = 18, Top = 14, AutoSize = true });
            Controls.Add(head);

            Ui.Label(this, "Merchant", 20, 74, 100, Theme.Body, Theme.Muted); Ui.Label(this, "Nove Marketplace", 140, 74, 220, Theme.BodyBold);
            Ui.Label(this, "Account", 20, 98, 100, Theme.Body, Theme.Muted); Ui.Label(this, maskedAccount, 140, 98, 220, Theme.BodyBold);
            Ui.Label(this, "Amount", 20, 122, 100, Theme.Body, Theme.Muted); Ui.Label(this, "BDT " + Money.Format(amount), 140, 118, 220, Theme.Heading);
            Ui.Label(this, "This is a demonstration page. No real payment is made.", 20, 156, 340, Theme.Small, Theme.Muted);

            _bar.Left = 20; _bar.Top = 184; _bar.Width = 340; _bar.Height = 8; _bar.Visible = false; Controls.Add(_bar);
            _status = Ui.Label(this, "", 20, 196, 340, Theme.Small, Theme.Green);

            _confirm = Ui.Button(this, "Confirm Payment", 20, 222, 170, ButtonStyle.Gold, Confirm_Click, 32);
            _cancel = Ui.Button(this, "Cancel", 200, 222, 90, ButtonStyle.Outline, null, 32);
            _cancel.DialogResult = DialogResult.Cancel;
            AcceptButton = _confirm; CancelButton = _cancel;
            _timer.Tick += Timer_Tick;
            FormClosed += (s, e) => _timer.Dispose();
        }

        private void Confirm_Click(object sender, EventArgs e)
        {
            _confirm.Enabled = false; _cancel.Enabled = false;
            _bar.Visible = true; _bar.Value = 0; _status.Text = "Contacting the payment provider...";
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_bar.Value < 100) { _bar.Value = Math.Min(100, _bar.Value + 5); return; }
            _timer.Stop();
            _status.Text = "Payment confirmed.";
            DialogResult = DialogResult.OK;
        }
    }
}
