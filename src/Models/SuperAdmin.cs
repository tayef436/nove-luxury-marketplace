using System.Windows.Forms;
using Nove.Forms.SuperAdminArea;

namespace Nove.Models
{
    public class SuperAdmin : User
    {
        public override UserRole Role { get { return UserRole.SuperAdmin; } }
        public override string RoleLabel { get { return "Super Admin"; } }
        public override Form CreateShell() { return new SuperAdminShell(this); }
        public override string Greeting() { return "Platform control - " + FullName; }
    }
}
