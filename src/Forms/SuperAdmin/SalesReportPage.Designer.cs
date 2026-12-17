using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.SuperAdminArea
{
    partial class SalesReportPage
    {
        private DateTimePicker dtFrom, dtTo;
        private ComboBox cboBrand;
        private NoveButton btnGenerate, btnExport;
        private NoveGrid grid;
        private KpiCard cardRevenue, cardCommission, cardTop;

        private void BuildUi()
        {
            SuspendLayout();
            Ui.Label(this, "From", 20, 14, 130, Theme.BodyBold);
            dtFrom = NewDate(20, 31);
            Ui.Label(this, "To", 160, 14, 130, Theme.BodyBold);
            dtTo = NewDate(160, 31);
            Ui.Label(this, "Brand", 300, 14, 170, Theme.BodyBold);
            cboBrand = Ui.Combo(this, 300, 31, 170, "All Brands");
            btnGenerate = Ui.Button(this, "Generate Report", 480, 31, 140, ButtonStyle.Gold, btnGenerate_Click);
            btnExport = Ui.Button(this, "Export CSV", 628, 31, 100, ButtonStyle.Outline, btnExport_Click);

            grid = Ui.Grid(this, 20, 78, 780, 245);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            cardRevenue = new KpiCard("Total revenue", Theme.Gold) { Top = 445, Left = 20, Width = 250, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            cardCommission = new KpiCard("Platform commission", Theme.Green) { Top = 445, Left = 285, Width = 250, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            cardTop = new KpiCard("Top brand", Theme.Gold) { Top = 445, Left = 550, Width = 250, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            Controls.Add(cardRevenue); Controls.Add(cardCommission); Controls.Add(cardTop);

            Resize += (s, e) =>
            {
                int w = ClientSize.Width; int cw = (w - 40 - 30) / 3;
                grid.Width = w - 40; grid.Height = Math.Max(100, ClientSize.Height - 78 - 80);
                cardRevenue.Width = cw; cardCommission.Left = 20 + cw + 15; cardCommission.Width = cw; cardTop.Left = 20 + 2 * (cw + 15); cardTop.Width = cw;
            };
            ResumeLayout(true);
        }

        private DateTimePicker NewDate(int x, int y)
        {
            var d = new DateTimePicker { Left = x, Top = y, Width = 130, Format = DateTimePickerFormat.Custom, CustomFormat = "dd MMM yyyy", Font = Theme.Body };
            Controls.Add(d);
            return d;
        }
    }
}
