using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Nove.Helpers;

namespace Nove.Controls
{
    /// <summary>Bar chart with a Monthly / Weekly switch. The data comes from the Loader delegate (weekly = true/false).</summary>
    public class SalesChartPanel : Panel
    {
        private readonly BarChart _chart = new BarChart();
        private readonly NoveButton _monthly, _weekly;
        private bool _isWeekly;

        /// <summary>Returns rows Period, Sales, Commission.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<bool, DataTable> Loader { get; set; }
        public bool ShowCommission { get; set; }

        public SalesChartPanel()
        {
            BackColor = Color.White;
            _chart.Dock = DockStyle.Fill;
            Controls.Add(_chart);
            _monthly = new NoveButton { Text = "Monthly", Width = 66, Height = 20, Left = 200, Top = 5, Style = ButtonStyle.Black, Font = Theme.Small };
            _weekly = new NoveButton { Text = "Weekly", Width = 66, Height = 20, Left = 270, Top = 5, Style = ButtonStyle.Outline, Font = Theme.Small };
            _monthly.Click += (s, e) => { _isWeekly = false; Reload(); };
            _weekly.Click += (s, e) => { _isWeekly = true; Reload(); };
            Controls.Add(_monthly); Controls.Add(_weekly);
            _monthly.BringToFront(); _weekly.BringToFront();
        }

        public void Reload()
        {
            _monthly.Style = _isWeekly ? ButtonStyle.Outline : ButtonStyle.Black;
            _weekly.Style = _isWeekly ? ButtonStyle.Black : ButtonStyle.Outline;
            _chart.ChartTitle = _isWeekly ? "Weekly Sales (BDT)" : "Monthly Sales (BDT)";
            _chart.SeriesAName = ShowCommission ? "Revenue" : "Sales";
            DataTable dt = Loader == null ? new DataTable() : Loader(_isWeekly);

            int skip = 0;
            int keep = _isWeekly ? 8 : 12;
            if (dt.Rows.Count > keep) skip = dt.Rows.Count - keep;
            int n = Math.Max(0, dt.Rows.Count - skip);
            var labels = new string[n]; var a = new decimal[n]; var b = new decimal[n];
            bool manyYears = false;
            if (!_isWeekly && dt.Rows.Count > 0)
                manyYears = dt.Rows[0]["Period"].ToString().Substring(0, 4) != dt.Rows[dt.Rows.Count - 1]["Period"].ToString().Substring(0, 4);
            for (int i = 0; i < n; i++)
            {
                DataRow r = dt.Rows[i + skip];
                if (_isWeekly) labels[i] = Convert.ToDateTime(r["Period"]).ToString("dd MMM", CultureInfo.InvariantCulture);
                else
                {
                    DateTime d = DateTime.ParseExact(r["Period"].ToString(), "yyyy-MM", CultureInfo.InvariantCulture);
                    labels[i] = d.ToString(manyYears ? "MMM yy" : "MMM", CultureInfo.InvariantCulture);
                }
                a[i] = Convert.ToDecimal(r["Sales"]);
                b[i] = Convert.ToDecimal(r["Commission"]);
            }
            _chart.SetData(labels, a, ShowCommission ? b : null);
        }
    }
}
