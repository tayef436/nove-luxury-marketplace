using System;
using System.Data;
using Nove.DataAccess;
using Nove.Models;

namespace Nove.Repositories
{
    public class UserRepository
    {
        private const string Select =
            "SELECT u.UserId, u.FullName, u.Email, u.PasswordHash, u.Phone, u.Address, u.UserType, u.Status, u.CreatedAt, " +
            "s.ShopId, s.ShopName, s.Status AS ShopStatus " +
            "FROM Users u LEFT JOIN Shops s ON s.OwnerId = u.UserId ";

        /// <summary>FACTORY: builds the right subclass from the UserType column.</summary>
        private static User Build(DataRow r)
        {
            string type = r["UserType"].ToString();
            User u;
            if (type == "SuperAdmin") u = new SuperAdmin();
            else if (type == "Admin")
            {
                var b = new BrandOwner();
                b.ShopId = r["ShopId"] == DBNull.Value ? 0 : Convert.ToInt32(r["ShopId"]);
                b.ShopName = r["ShopName"] == DBNull.Value ? "" : r["ShopName"].ToString();
                b.ShopStatus = r["ShopStatus"] == DBNull.Value ? "" : r["ShopStatus"].ToString();
                u = b;
            }
            else u = new Customer();

            u.UserId = Convert.ToInt32(r["UserId"]);
            u.LoadPersisted(r["FullName"].ToString(), r["Email"].ToString(),
                r["Phone"] == DBNull.Value ? null : r["Phone"].ToString(),
                r["Address"] == DBNull.Value ? null : r["Address"].ToString());
            u.Status = r["Status"].ToString();
            u.CreatedAt = Convert.ToDateTime(r["CreatedAt"]);
            return u;
        }

        public User GetById(int id)
        {
            DataTable dt = Db.Table(Select + "WHERE u.UserId = @id", Db.P("@id", id));
            return dt.Rows.Count == 0 ? null : Build(dt.Rows[0]);
        }

        /// <summary>Returns the user when email + password hash match (no status checks - AuthService does those).</summary>
        public User FindByCredentials(string email, string passwordHash)
        {
            DataTable dt = Db.Table(Select + "WHERE u.Email = @e AND u.PasswordHash = @h",
                Db.P("@e", email), Db.P("@h", passwordHash));
            return dt.Rows.Count == 0 ? null : Build(dt.Rows[0]);
        }

        public bool EmailExists(string email)
        {
            return Db.ScalarInt("SELECT COUNT(*) FROM Users WHERE Email = @e", Db.P("@e", email)) > 0;
        }

        public bool ShopNameExists(string shopName)
        {
            return Db.ScalarInt("SELECT COUNT(*) FROM Shops WHERE ShopName = @n", Db.P("@n", shopName)) > 0;
        }

        public int CreateCustomer(string fullName, string email, string passwordHash, string phone, string address)
        {
            return Convert.ToInt32(Db.Scalar(
                "INSERT INTO Users (FullName, Email, PasswordHash, Phone, Address, UserType) " +
                "VALUES (@n, @e, @h, @p, @a, 'Customer'); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@n", fullName), Db.P("@e", email), Db.P("@h", passwordHash), Db.P("@p", phone), Db.P("@a", address)));
        }

        /// <summary>Creates the owner account and its Pending shop in one transaction.</summary>
        public int CreateBrandOwner(string fullName, string email, string passwordHash, string phone, string address, string shopName, string shopAddress)
        {
            using (var s = new DbSession())
            {
                s.Begin();
                int uid = Convert.ToInt32(s.Scalar(
                    "INSERT INTO Users (FullName, Email, PasswordHash, Phone, Address, UserType) " +
                    "VALUES (@n, @e, @h, @p, @a, 'Admin'); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    Db.P("@n", fullName), Db.P("@e", email), Db.P("@h", passwordHash), Db.P("@p", phone), Db.P("@a", address)));
                s.Run("INSERT INTO Shops (OwnerId, ShopName, Address, Status) VALUES (@o, @sn, @sa, 'Pending')",
                    Db.P("@o", uid), Db.P("@sn", shopName), Db.P("@sa", shopAddress));
                s.Commit();
                return uid;
            }
        }

        /// <summary>All Users form: search text + optional type + optional status (null = All).</summary>
        public DataTable Search(string text, string type, string status)
        {
            return Db.Table(
                "SELECT UserId, FullName, Email, UserType, Status, CreatedAt FROM Users " +
                "WHERE (FullName LIKE '%' + @t + '%' OR Email LIKE '%' + @t + '%') " +
                "AND (@type IS NULL OR UserType = @type) AND (@status IS NULL OR Status = @status) " +
                "ORDER BY UserId",
                Db.P("@t", text ?? ""), Db.P("@type", type), Db.P("@status", status));
        }

        /// <summary>Super Admin accounts can never be deactivated from the UI.</summary>
        public bool SetStatus(int userId, string status)
        {
            return Db.Run("UPDATE Users SET Status = @s WHERE UserId = @id AND UserType <> 'SuperAdmin'",
                Db.P("@s", status), Db.P("@id", userId)) > 0;
        }

        public void UpdateProfile(User u)
        {
            Db.Run("UPDATE Users SET FullName = @n, Phone = @p, Address = @a WHERE UserId = @id",
                Db.P("@n", u.FullName), Db.P("@p", u.Phone), Db.P("@a", u.Address), Db.P("@id", u.UserId));
        }

        /// <summary>Updates only when the current password hash matches; false = "Current password is wrong".</summary>
        public bool ChangePassword(int userId, string oldHash, string newHash)
        {
            return Db.Run("UPDATE Users SET PasswordHash = @new WHERE UserId = @id AND PasswordHash = @old",
                Db.P("@new", newHash), Db.P("@id", userId), Db.P("@old", oldHash)) > 0;
        }
    }
}
