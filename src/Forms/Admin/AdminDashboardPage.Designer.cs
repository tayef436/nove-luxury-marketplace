using System;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;
using Nove.Repositories;
using Nove.Services;

namespace Nove.Forms.AdminArea
{
    partial class AdminDashboardPage
    {
        private KpiCard cardSales, cardCommission, cardEarnings, cardLow;
        private NoveGrid gridRecent;
        private Panel pnlAlerts;
        private SalesChartPanel chartPanel;
        private Label lblRecent, lblAlerts;

        private void BuildUi()
        {
            SuspendLayout();
            cardSales = new KpiCard("Total sales", Theme.Gold);
            cardCommission = new KpiCard("Platform commission", Theme.Red);
            cardEarnings = new KpiCard("Net earnings", Theme.Green);
            cardLow = new KpiCard("Low-stock items", Theme.Amber);
            Controls.Add(cardSales); Controls.Add(cardCommission); Controls.Add(cardEarnings); Controls.Add(cardLow);

            lblRecent = Ui.Label(this, "Recent Sales", 20, 92, 300, Theme.BodyBold);
            lblAlerts = Ui.Label(this, "Low-Stock Alerts", 570, 92, 220, Theme.BodyBold);
            gridRecent = Ui.Grid(this, 20, 117, 540, 192);
            gridRecent.DoubleClick += gridRecent_DoubleClick;
            pnlAlerts = new Panel { Left = 570, Top = 117, Width = 230, Height = 192, BackColor = Theme.Page, AutoScroll = true };
            Controls.Add(pnlAlerts);

            chartPanel = new SalesChartPanel { Left = 20, Top = 322, Width = 780, Height = 190, ShowCommission = true };
            var rep = new ReportRepository();
            chartPanel.Loader = weekly =>
            {
                int shop = SessionContext.CurrentBrand.ShopId;
                return weekly ? rep.Weekly(shop) : rep.Monthly(shop);
            };
            Controls.Add(chartPanel);

            Resize += (s, e) => DoLayout();
            ResumeLayout(true);
            DoLayout();
        }

        private void DoLayout()
        {
            int w = ClientSize.Width, h = ClientSize.Height;
            int cw = (w - 40 - 45) / 4;
            var cards = new Control[] { cardSales, cardCommission, cardEarnings, cardLow };
            for (int i = 0; i < 4; i++) { cards[i].Left = 20 + i * (cw + 15); cards[i].Top = 17; cards[i].Width = cw; }
            int rightW = 230;
            gridRecent.SetBounds(20, 117, w - 40 - rightW - 15, 192);
            lblAlerts.Left = w - 20 - rightW; pnlAlerts.SetBounds(w - 20 - rightW, 117, rightW, 192);
            chartPanel.SetBounds(20, 322, w - 40, Math.Max(150, h - 322 - 14));
        }
    }
}
