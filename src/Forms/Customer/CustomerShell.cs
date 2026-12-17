using System.Collections.Generic;
using Nove.AbstractClasses;
using Nove.Forms.Shared;
using Nove.Models;

namespace Nove.Forms.CustomerArea
{
    /// <summary>Window of a customer: black top bar instead of a sidebar (as in the mock-ups).</summary>
    public class CustomerShell : RoleShellForm
    {
        public CustomerShell(User user) : base(user) { }

        protected override bool UseTopNav { get { return true; } }

        protected override IList<NavItem> BuildMenu()
        {
            return new List<NavItem>
            {
                new NavItem("Home / Browse", () => new BrowsePage()),
                new NavItem("My Cart", () => new CartPage()),
                new NavItem("Order History", () => new OrderHistoryPage()),
                new NavItem("My Profile", () => new ProfilePage())
            };
        }
    }
}
