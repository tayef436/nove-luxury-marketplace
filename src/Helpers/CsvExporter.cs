using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Nove.Helpers
{
    public static class CsvExporter
    {
        /// <summary>Asks for a file name and writes the table as CSV (UTF-8 with BOM so Excel shows accents correctly).</summary>
        public static void Export(DataTable table, string suggestedName)
        {
            if (table == null || table.Rows.Count == 0) { Ui.Info("There is nothing to export."); return; }
            using (var dlg = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = suggestedName + "_" + DateTime.Today.ToString("yyyyMMdd") + ".csv" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                var sb = new StringBuilder();
                for (int c = 0; c < table.Columns.Count; c++) { if (c > 0) sb.Append(','); sb.Append(Quote(table.Columns[c].ColumnName)); }
                sb.AppendLine();
                foreach (DataRow r in table.Rows)
                {
                    for (int c = 0; c < table.Columns.Count; c++)
                    {
                        if (c > 0) sb.Append(',');
                        object v = r[c];
                        sb.Append(Quote(v == DBNull.Value ? "" : v is DateTime ? ((DateTime)v).ToString("yyyy-MM-dd") : Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture)));
                    }
                    sb.AppendLine();
                }
                File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
                Ui.Info("Saved " + table.Rows.Count + " rows to:\n" + dlg.FileName, "Export complete");
            }
        }

        private static string Quote(string s)
        {
            if (s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0) return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}
