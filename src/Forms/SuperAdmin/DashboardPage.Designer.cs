using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;
using Nove.Repositories;

namespace Nove.Forms.SuperAdminArea
{
    partial class DashboardPage
    {
        private KpiCard cardRevenue, cardCommission, cardOrders, cardPending;
        private NoveGrid gridBrands;
        private SalesChartPanel chartPanel;
        private Panel pnlAlerts;
        private NoveButton btnReview, btnLow;
        private Label lblBrandHead, lblAlertHead;

        private void BuildUi()
        {
            SuspendLayout();
            cardRevenue = new KpiCard("Total revenue", Theme.Gold);
            cardCommission = new KpiCard("Commission earned", Theme.Green);
            cardOrders = new KpiCard("Total orders", Theme.Gold);
            cardPending = new KpiCard("Pending brands", Theme.Amber);
            Controls.Add(cardRevenue); Controls.Add(cardCommission); Controls.Add(cardOrders); Controls.Add(cardPending);

            lblBrandHead = Ui.Label(this, "Revenue & Commission by Brand (BDT)", 20, 92, 400, Theme.BodyBold);
            lblAlertHead = Ui.Label(this, "Alerts", 500, 92, 300, Theme.BodyBold);

            gridBrands = Ui.Grid(this, 20, 117, 460, 192);
            pnlAlerts = new Panel { Left = 500, Top = 117, Width = 300, Height = 192, BackColor = Theme.Page };
            Controls.Add(pnlAlerts);
            btnReview = new NoveButton { Text = "Review Brands", Left = 0, Width = 120, Height = 28, Style = ButtonStyle.Gold };
            btnLow = new NoveButton { Text = "Low-Rated Brands", Left = 128, Width = 140, Height = 28, Style = ButtonStyle.Outline };
            btnReview.Click += btnReview_Click; btnLow.Click += btnLow_Click;

            chartPanel = new SalesChartPanel { Left = 20, Top = 322, Width = 780, Height = 190, ShowCommission = true };
            var shared = new ReportRepository();
            chartPanel.Loader = weekly => weekly ? shared.Weekly(null) : shared.Monthly(null);
            Controls.Add(chartPanel);

            Resize += (s, e) => DoLayout();
            ResumeLayout(true);
            DoLayout();
        }

        private void DoLayout()
        {
            int w = ClientSize.Width, h = ClientSize.Height;
            int cw = (w - 40 - 45) / 4;
            var cards = new Control[] { cardRevenue, cardCommission, cardOrders, cardPending };
            for (int i = 0; i < 4; i++) { cards[i].Left = 20 + i * (cw + 15); cards[i].Top = 17; cards[i].Width = cw; }
            int rightW = Math.Max(280, Math.Min(340, w / 3));
            int leftW = w - 40 - rightW - 15;
            gridBrands.SetBounds(20, 117, leftW, 192);
            lblAlertHead.Left = 20 + leftW + 15; pnlAlerts.SetBounds(20 + leftW + 15, 117, rightW, 192);
            btnLow.Left = rightW - btnLow.Width;
            chartPanel.SetBounds(20, 322, w - 40, Math.Max(150, h - 322 - 14));
        }
    }
}
