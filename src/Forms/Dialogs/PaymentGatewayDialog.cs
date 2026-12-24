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
    public partial class PaymentGatewayDialog : Form
    {
        private readonly Timer _timer = new Timer { Interval = 40 };

        public PaymentGatewayDialog(string method, decimal amount, string maskedAccount)
        {
            InitializeComponent();
            Text = method + " - secure payment (demo)";
            lblGateway.Text = method + " Payment Gateway";
            lblAccount.Text = maskedAccount;
            lblAmount.Text = "BDT " + Money.Format(amount);
            _timer.Tick += Timer_Tick;
            FormClosed += (s, e) => _timer.Dispose();
        }

        private void Confirm_Click(object sender, EventArgs e)
        {
            btnConfirm.Enabled = false; btnCancel.Enabled = false;
            progressBar.Visible = true; progressBar.Value = 0; lblStatus.Text = "Contacting the payment provider...";
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (progressBar.Value < 100) { progressBar.Value = Math.Min(100, progressBar.Value + 5); return; }
            _timer.Stop();
            lblStatus.Text = "Payment confirmed.";
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;  
            Close();
        }
    }
}
