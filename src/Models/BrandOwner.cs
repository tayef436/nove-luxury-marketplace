using System.Windows.Forms;
using Nove.Forms.AdminArea;

namespace Nove.Models
{
    /// <summary>The "Admin" role in the database: a brand owner who manages exactly one shop.</summary>
    public class BrandOwner : User
    {
        public int ShopId { get; set; }
        public string ShopName { get; set; }
        public string ShopStatus { get; set; }

        public override UserRole Role { get { return UserRole.Admin; } }
        public override string RoleLabel { get { return "Admin"; } }
        public override Form CreateShell() { return new AdminShell(this); }
        public override string Greeting() { return ShopName + " - " + FullName; }
    }
}
