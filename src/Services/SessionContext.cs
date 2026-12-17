using Nove.Models;

namespace Nove.Services
{
    /// <summary>Who is logged in right now.</summary>
    public static class SessionContext
    {
        public static User CurrentUser { get; set; }
        public static BrandOwner CurrentBrand { get { return CurrentUser as BrandOwner; } }
        public static void Clear() { CurrentUser = null; }
    }
}
