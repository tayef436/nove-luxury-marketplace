using System.Windows.Forms;
using Nove.Forms.CustomerArea;

namespace Nove.Models
{
    public class Customer : User
    {
        public override UserRole Role { get { return UserRole.Customer; } }
        public override string RoleLabel { get { return "Customer"; } }
        public override Form CreateShell() { return new CustomerShell(this); }
    }
}
