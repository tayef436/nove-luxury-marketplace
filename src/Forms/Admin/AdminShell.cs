using System.Collections.Generic;
using Nove.AbstractClasses;
using Nove.Forms.Shared;
using Nove.Models;

namespace Nove.Forms.AdminArea
{
    /// <summary>Window of a brand owner: black sidebar, every page shows only this brand's data.</summary>
    public class AdminShell : RoleShellForm
    {
        public AdminShell(User user) : base(user) { }

        protected override IList<NavItem> BuildMenu()
        {
            return new List<NavItem>
            {
                new NavItem("Dashboard", () => new AdminDashboardPage()),
                new NavItem("Product Management", () => new ProductManagementPage()),
                new NavItem("Inventory", () => new InventoryPage()),
                new NavItem("Sales & Earnings", () => new SalesEarningsPage()),
                new NavItem("Manage Orders", () => new ManageOrdersPage()),
                new NavItem("Manage Offers", () => new ManageOffersPage()),
                new NavItem("Product Reviews", () => new ProductReviewsPage()),
                new NavItem("My Profile", () => new ProfilePage())
            };
        }
    }
}
