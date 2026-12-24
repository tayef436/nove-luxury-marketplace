using Nove.Controls;
using System.Drawing;
using System;
using System.Data;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Helpers;
using Nove.Models;
using Nove.Repositories;

namespace Nove.Forms.SuperAdminArea
{
    public partial class ManageCategoriesPage : PageControl
    {
        private readonly CategoryRepository _cats = new CategoryRepository();

        public ManageCategoriesPage() { InitializeComponent(); }

        public override string PageTitle { get { return "Manage Categories"; } }
        public override void OnPageShown() { Run(LoadData); }

        private void LoadData()
        {
            var dt = new DataTable();
            dt.Columns.Add("CategoryId", typeof(int)); dt.Columns.Add("Category", typeof(string)); dt.Columns.Add("Products", typeof(int));
            foreach (Category c in _cats.Search(txtSearch.Text.Trim())) dt.Rows.Add(c.CategoryId, c.CategoryName, c.ProductCount);
            grid.SetData(dt);
            grid.Center("Products").Center("CategoryId").Title("CategoryId", "ID").Weight("CategoryId", 25).Weight("Products", 40);
            lblCount.Text = grid.Rows.Count + " categories";
            ShowSelected();
        }

        private void ShowSelected()
        {
            string name = grid.SelectedText("Category");
            if (name != null) txtName.Text = name;
            btnRename.Enabled = btnDelete.Enabled = name != null;
        }

        private void grid_SelectionChanged(object sender, EventArgs e) { ShowSelected(); }
        private void txtSearch_TextChanged(object sender, EventArgs e) { Run(LoadData); }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Run(delegate
            {
                _cats.Add(new Category { CategoryName = txtName.Text });
                txtSearch.Text = "";
                LoadData();
                Ui.Info("Category added.");
            });
        }

        private void btnRename_Click(object sender, EventArgs e)
        {
            int id = grid.SelectedInt("CategoryId");
            if (id == 0) return;
            Run(delegate
            {
                _cats.Update(new Category { CategoryId = id, CategoryName = txtName.Text });
                LoadData();
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = grid.SelectedInt("CategoryId");
            if (id == 0) return;
            if (!Ui.Confirm("Delete the category \"" + grid.SelectedText("Category") + "\"?")) return;
            Run(delegate { _cats.Delete(id); LoadData(); });
        }
    }
}
