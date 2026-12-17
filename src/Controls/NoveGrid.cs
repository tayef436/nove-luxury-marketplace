using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Nove.Helpers;

namespace Nove.Controls
{
    /// <summary>DataGridView dressed like the mock-ups: black header, 26 px rows, gold selection, no row header.</summary>
    public class NoveGrid : DataGridView
    {
        /// <summary>Raised when a button cell is clicked: (row index, column name).</summary>
        public event Action<int, string> ButtonClicked;

        public NoveGrid()
        {
            DoubleBuffered = true;
            ReadOnly = true;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            AllowUserToOrderColumns = false;
            RowHeadersVisible = false;
            MultiSelect = false;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BackgroundColor = Theme.Page;
            BorderStyle = BorderStyle.FixedSingle;
            GridColor = Theme.Border;
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            EnableHeadersVisualStyles = false;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ColumnHeadersHeight = 26;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ColumnHeadersDefaultCellStyle.BackColor = Theme.Black;
            ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            ColumnHeadersDefaultCellStyle.Font = Theme.BodyBold;
            ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Black;
            ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            RowTemplate.Height = 26;
            DefaultCellStyle.BackColor = Color.White;
            DefaultCellStyle.ForeColor = Theme.Text;
            DefaultCellStyle.Font = Theme.Body;
            DefaultCellStyle.SelectionBackColor = Theme.RowSelected;
            DefaultCellStyle.SelectionForeColor = Theme.Black;
            DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            Font = Theme.Body;
        }

        /// <summary>Binds a table and applies display rules by column name.</summary>
        public void SetData(DataTable table, params string[] moneyColumns)
        {
            DataSource = null;
            Columns.Clear();
            DataSource = table;
            foreach (DataGridViewColumn c in Columns)
            {
                c.SortMode = DataGridViewColumnSortMode.Automatic;
                if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "yyyy-MM-dd";
            }
            foreach (string m in moneyColumns) Money(m);
            if (Rows.Count > 0) { ClearSelection(); Rows[0].Selected = true; }
        }

        public NoveGrid Money(string column)
        {
            if (Columns.Contains(column))
            {
                Columns[column].DefaultCellStyle.Format = "N0";
                Columns[column].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                Columns[column].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            return this;
        }

        public NoveGrid Center(string column)
        {
            if (Columns.Contains(column))
            {
                Columns[column].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Columns[column].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            return this;
        }

        public NoveGrid HideCols(params string[] columns)
        {
            foreach (string c in columns) if (Columns.Contains(c)) Columns[c].Visible = false;
            return this;
        }

        public NoveGrid Weight(string column, int weight)
        {
            if (Columns.Contains(column)) Columns[column].FillWeight = weight;
            return this;
        }

        public NoveGrid Title(string column, string header)
        {
            if (Columns.Contains(column)) Columns[column].HeaderText = header;
            return this;
        }

        public NoveGrid AddButton(string name, string text, int weight)
        {
            var col = new DataGridViewButtonColumn
            {
                Name = name, HeaderText = "", Text = text, UseColumnTextForButtonValue = true, FlatStyle = FlatStyle.Flat, FillWeight = weight
            };
            col.DefaultCellStyle.BackColor = Color.White;
            col.DefaultCellStyle.ForeColor = Theme.Text;
            col.DefaultCellStyle.SelectionBackColor = Theme.HeadingFill;
            col.DefaultCellStyle.SelectionForeColor = Theme.Black;
            Columns.Add(col);
            return this;
        }

        protected override void OnCellContentClick(DataGridViewCellEventArgs e)
        {
            base.OnCellContentClick(e);
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && Columns[e.ColumnIndex] is DataGridViewButtonColumn && ButtonClicked != null)
                ButtonClicked(e.RowIndex, Columns[e.ColumnIndex].Name);
        }

        protected override void OnCellFormatting(DataGridViewCellFormattingEventArgs e)
        {
            base.OnCellFormatting(e);
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
            string col = Columns[e.ColumnIndex].Name;
            if (col == "Status" || col == "StockState" || col == "ShopStatus")
            {
                string v = e.Value.ToString();
                Color c = Theme.Text;
                if (v == "Approved" || v == "Active" || v == "Delivered" || v == "OK") c = Theme.Green;
                else if (v == "Pending" || v == "Processing" || v == "Upcoming") c = Theme.Amber;
                else if (v == "Rejected" || v == "Suspended" || v == "Inactive" || v == "Expired" || v == "LOW STOCK" || v == "Low") c = Theme.Red;
                else if (v == "Shipped") c = ColorTranslator.FromHtml("#1f5f9e");
                e.CellStyle.ForeColor = c;
                e.CellStyle.Font = Theme.BodyBold;
            }
        }

        /// <summary>Selects the row whose (integer) column equals value, e.g. to keep the selection after a reload.</summary>
        public bool SelectWhere(string column, int value)
        {
            if (!Columns.Contains(column)) return false;
            DataGridViewColumn firstVisible = null;
            foreach (DataGridViewColumn c in Columns) if (c.Visible) { firstVisible = c; break; }
            if (firstVisible == null) return false;
            foreach (DataGridViewRow r in Rows)
            {
                object v = r.Cells[column].Value;
                if (v != null && v != DBNull.Value && Convert.ToInt32(v) == value)
                {
                    CurrentCell = r.Cells[firstVisible.Index];
                    ClearSelection();
                    r.Selected = true;
                    return true;
                }
            }
            return false;
        }

        /// <summary>Value of a column in the selected row (null when nothing is selected).</summary>
        public object SelectedValue(string column)
        {
            if (CurrentRow == null || !Columns.Contains(column)) return null;
            return CurrentRow.Cells[column].Value;
        }

        public int SelectedInt(string column)
        {
            object v = SelectedValue(column);
            return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
        }

        public string SelectedText(string column)
        {
            object v = SelectedValue(column);
            return v == null || v == DBNull.Value ? null : v.ToString();
        }
    }
}
