using System;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.AdminArea
{
    partial class SalesEarningsPage
    {
        private DateTimePicker dtFrom, dtTo;
        private NoveButton btnGenerate, btnExport;
        private NoveGrid grid;
        private KpiCard cardGross, cardCommission, cardNet;

        private void BuildUi()
        {
            SuspendLayout();
            Ui.Label(this, "From", 15, 14, 130, Theme.BodyBold);
            dtFrom = NewDate(15, 31);
            Ui.Label(this, "To", 155, 14, 130, Theme.BodyBold);
            dtTo = NewDate(155, 31);
            btnGenerate = Ui.Button(this, "Generate", 295, 30, 120, ButtonStyle.Gold, btnGenerate_Click);
            btnExport = Ui.Button(this, "Export CSV", 423, 30, 100, ButtonStyle.Outline, btnExport_Click);

            grid = Ui.Grid(this, 15, 78, 790, 340);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            cardGross = new KpiCard("Gross sales", Theme.Gold) { Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            cardCommission = new KpiCard("Commission", Theme.Red) { Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            cardNet = new KpiCard("Net earnings", Theme.Green) { Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            Controls.Add(cardGross); Controls.Add(cardCommission); Controls.Add(cardNet);

            Resize += (s, e) =>
            {
                int w = ClientSize.Width, h = ClientSize.Height; int cw = (w - 30 - 30) / 3;
                grid.Width = w - 30; grid.Height = Math.Max(100, h - 78 - 82);
                var c = new Control[] { cardGross, cardCommission, cardNet };
                for (int i = 0; i < 3; i++) { c[i].Left = 15 + i * (cw + 15); c[i].Width = cw; c[i].Top = h - 70; }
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
