using Nove.Controls;
using System.Drawing;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Forms.Dialogs;
using Nove.Helpers;
using Nove.Repositories;

namespace Nove.Forms.AdminArea
{
    public partial class InventoryPage : PageControl
    {
        private readonly ProductRepository _products = new ProductRepository();

        public InventoryPage() { InitializeComponent(); WireUp(); }

        public override string PageTitle { get { return "Inventory"; } }
        public override void OnPageShown() { LoadData(); }

        private void LoadData()
        {
            int keep = grid.SelectedInt("ProductId");
            DataTable dt = _products.Inventory(MyShopId);
            grid.SetData(dt);
            grid.HideCols("ProductId").Center("Code").Center("Sold").Center("InStock").Center("MinStock").Center("StockState")
                .Weight("Code", 40).Weight("Name", 200).Title("Code", "ID").Title("Name", "Product").Title("InStock", "In Stock").Title("MinStock", "Min Stock").Title("StockState", "Status");
            foreach (DataGridViewRow r in grid.Rows)
                if (Convert.ToString(r.Cells["StockState"].Value) == "LOW STOCK") r.DefaultCellStyle.BackColor = Theme.ErrorBanner;
            if (keep != 0) grid.SelectWhere("ProductId", keep);

            int units = 0, stock = 0, low = 0;
            var lowNames = new System.Collections.Generic.List<string>();
            foreach (DataRow r in dt.Rows)
            {
                units += Convert.ToInt32(r["Sold"]); stock += Convert.ToInt32(r["InStock"]);
                if (r["StockState"].ToString() == "LOW STOCK") { low++; lowNames.Add(r["Name"].ToString()); }
            }
            cardProducts.Value = dt.Rows.Count.ToString(); cardSold.Value = units.ToString(); cardStock.Value = stock.ToString(); cardLow.Value = low.ToString();
            if (low > 0)
            {
                lblBanner.Text = low + (low == 1 ? " product is" : " products are") + " below the minimum stock level: " + string.Join(", ", lowNames);
                lblBanner.BackColor = Theme.ErrorBanner;
            }
            else
            {
                lblBanner.Text = "All products are at or above their minimum stock level.";
                lblBanner.BackColor = Theme.OkBanner;
            }
            btnRestock.Enabled = grid.SelectedInt("ProductId") != 0;
        }

        private void grid_SelectionChanged(object sender, EventArgs e) { btnRestock.Enabled = grid.SelectedInt("ProductId") != 0; }

        private void btnRestock_Click(object sender, EventArgs e)
        {
            int id = grid.SelectedInt("ProductId");
            if (id == 0) { Ui.Info("Select a product first."); return; }
            using (var d = new RestockDialog(grid.SelectedText("Name"), grid.SelectedInt("InStock")))
            {
                if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                Run(delegate
                {
                    _products.Restock(id, MyShopId, d.Quantity);
                    LoadData();
                    Ui.Info(d.Quantity + " units added.");
                });
            }
        }

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
            Resize += (s, e) =>
            {
            int w = ClientSize.Width; int cw = (w - 30 - 45) / 4;
            var cards = new Control[] { cardProducts, cardSold, cardStock, cardLow };
            for (int i = 0; i < 4; i++) { cards[i].Left = 15 + i * (cw + 15); cards[i].Top = 17; cards[i].Width = cw; }
            lblBanner.Width = w - 30;
            };
        }
    }
}
