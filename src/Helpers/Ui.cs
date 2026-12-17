using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.DataAccess;

namespace Nove.Helpers
{
    /// <summary>Small factory + message helpers so the form layout code stays short and every control looks the same.</summary>
    public static class Ui
    {
        public static Label Label(Control parent, string text, int x, int y, int w = 0, Font font = null, Color? color = null)
        {
            var l = new Label
            {
                Text = text, Left = x, Top = y, AutoSize = w == 0, Font = font ?? Theme.Body,
                ForeColor = color ?? Theme.Text, BackColor = Color.Transparent
            };
            if (w > 0) { l.Width = w; l.Height = Math.Max(18, l.Font.Height + 3); l.AutoEllipsis = true; }
            parent.Controls.Add(l);
            return l;
        }

        public static TextBox Text(Control parent, int x, int y, int w, bool password = false, int maxLength = 0)
        {
            var t = new TextBox { Left = x, Top = y, Width = w, Font = Theme.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
            if (password) t.UseSystemPasswordChar = true;
            if (maxLength > 0) t.MaxLength = maxLength;
            parent.Controls.Add(t);
            return t;
        }

        public static ComboBox Combo(Control parent, int x, int y, int w, params object[] items)
        {
            var c = new ComboBox { Left = x, Top = y, Width = w, DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Body, FlatStyle = FlatStyle.Flat, BackColor = Color.White };
            if (items.Length > 0) { c.Items.AddRange(items); c.SelectedIndex = 0; }
            parent.Controls.Add(c);
            return c;
        }

        public static NoveButton Button(Control parent, string text, int x, int y, int w, ButtonStyle style, EventHandler click, int h = 28)
        {
            var b = new NoveButton { Text = text, Left = x, Top = y, Width = w, Height = h, Style = style };
            if (click != null) b.Click += click;
            parent.Controls.Add(b);
            return b;
        }

        /// <summary>White panel with a thin border (the "card" of the mock-ups).</summary>
        public static Panel Card(Control parent, int x, int y, int w, int h)
        {
            var p = new BorderPanel { Left = x, Top = y, Width = w, Height = h, BackColor = Color.White };
            parent.Controls.Add(p);
            return p;
        }

        public static NoveGrid Grid(Control parent, int x, int y, int w, int h)
        {
            var g = new NoveGrid { Left = x, Top = y, Width = w, Height = h };
            parent.Controls.Add(g);
            return g;
        }

        // ---------- validation look: red background + "✖ message" under the field ----------
        public static Label ErrorLabel(Control parent, int x, int y, int w)
        {
            var l = Label(parent, "", x, y, w, Theme.Small, Theme.Red);
            l.Visible = false;
            return l;
        }

        public static void SetError(Control field, Label message, string text)
        {
            bool bad = !string.IsNullOrEmpty(text);
            field.BackColor = bad ? Theme.ErrorFill : Color.White;
            message.Text = bad ? "\u2716 " + text : "";
            message.Visible = bad;
        }

        /// <summary>Shows a dialog modally over a dimmed copy of the owner window (like the "Write Review" mock-up).</summary>
        public static DialogResult ShowDimmed(Form dialog, Form owner)
        {
            using (var dim = new Form
            {
                FormBorderStyle = FormBorderStyle.None, StartPosition = FormStartPosition.Manual, ShowInTaskbar = false,
                BackColor = Color.Black, Opacity = 0.45, Bounds = owner.Bounds
            })
            {
                dim.Show(owner);
                try { return dialog.ShowDialog(dim); }
                finally { dim.Close(); }
            }
        }

        // ---------- message boxes ----------
        public static void Error(string message, string title = "Nove") { MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        public static void Info(string message, string title = "Nove") { MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        public static void Warn(string message, string title = "Nove") { MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        public static bool Confirm(string message, string title = "Please confirm")
        {
            return MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        /// <summary>
        /// Runs a UI action and turns exceptions into friendly messages:
        /// NoveException = a business rule (shown as it is); SqlException = database problem; anything else = unexpected.
        /// Returns true when the action finished without an error.
        /// </summary>
        public static bool Guard(Action action, string title = "Nove")
        {
            try { action(); return true; }
            catch (NoveException ex) { Warn(ex.Message, title); }
            catch (SqlException ex) { Error(DescribeSql(ex), "Database error"); }
            catch (InvalidOperationException ex) when (ex.Message.IndexOf("connection", StringComparison.OrdinalIgnoreCase) >= 0)
            { Error("Cannot reach the database.\n\nCheck the connection string in App.config and that SQL Server is running.\n\n" + ex.Message, "Database error"); }
            catch (Exception ex) { Error("Something went wrong:\n" + ex.Message, title); }
            return false;
        }

        private static string DescribeSql(SqlException ex)
        {
            switch (ex.Number)
            {
                case -1: case 2: case 53: case 233: case 10060: case 10061:
                    return "Cannot connect to SQL Server.\n\nCheck the Server name in App.config (e.g. .\\SQLEXPRESS) and that the SQL Server service is running.";
                case 4060:
                    return "The database 'Nove' was not found.\n\nRun Database\\01_schema_and_seed.sql in SQL Server Management Studio first.";
                case 18456:
                    return "SQL Server refused the login for this Windows user.\n\nAdd your Windows account as a login, or change the connection string in App.config.";
                case 547:
                    return "This record is linked to other data, so the operation was refused.";
                case 2627: case 2601:
                    return "That value already exists (duplicate).";
                case 208:
                    return "A table is missing. Run Database\\01_schema_and_seed.sql first.";
                default:
                    return "SQL Server reported an error:\n" + ex.Message;
            }
        }
    }

    public class BorderPanel : Panel
    {
        public BorderPanel() { DoubleBuffered = true; }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var p = new Pen(Theme.Border)) e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
        }
    }
}
