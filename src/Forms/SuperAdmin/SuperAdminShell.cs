using System.Collections.Generic;
using Nove.AbstractClasses;
using Nove.Models;

namespace Nove.Forms.SuperAdminArea
{
    /// <summary>Window of the platform owner: black sidebar with six pages.</summary>
    public class SuperAdminShell : RoleShellForm
    {
        public SuperAdminShell(User user) : base(user) { }

        protected override IList<NavItem> BuildMenu()
        {
            return new List<NavItem>
            {
                new NavItem("Dashboard", () => new DashboardPage()),
                new NavItem("Manage Brands", () => new ManageBrandsPage()),
                new NavItem("Sales & Commission Report", () => new SalesReportPage()),
                new NavItem("All Users", () => new AllUsersPage()),
                new NavItem("Manage Categories", () => new ManageCategoriesPage()),
                new NavItem("Moderate Reviews", () => new ModerateReviewsPage())
            };
        }
    }
}
