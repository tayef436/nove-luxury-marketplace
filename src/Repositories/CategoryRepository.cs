using System;
using System.Collections.Generic;
using System.Data;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Models;

namespace Nove.Repositories
{
    public class CategoryRepository : BaseRepository<Category>
    {
        protected override string SelectSql
        {
            get
            {
                return "SELECT c.CategoryId, c.CategoryName, (SELECT COUNT(*) FROM Products p WHERE p.CategoryId = c.CategoryId) AS Products " +
                       "FROM Categories c";
            }
        }
        protected override string KeyColumn { get { return "c.CategoryId"; } }
        protected override string OrderBy { get { return "ORDER BY c.CategoryId"; } }

        protected override Category Map(DataRow r)
        {
            return new Category { CategoryId = Int(r, "CategoryId"), CategoryName = Str(r, "CategoryName"), ProductCount = Int(r, "Products") };
        }

        public IList<Category> Search(string text)
        {
            DataTable dt = Db.Table(SelectSql + " WHERE c.CategoryName LIKE '%' + @t + '%' " + OrderBy, Db.P("@t", text ?? ""));
            return MapAll(dt);
        }

        public override int Add(Category c)
        {
            if (Db.ScalarInt("SELECT COUNT(*) FROM Categories WHERE CategoryName = @n", Db.P("@n", c.CategoryName)) > 0)
                throw new NoveException("A category named \"" + c.CategoryName + "\" already exists.");
            return Convert.ToInt32(Db.Scalar("INSERT INTO Categories (CategoryName) VALUES (@n); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@n", c.CategoryName)));
        }

        public override bool Update(Category c)
        {
            if (Db.ScalarInt("SELECT COUNT(*) FROM Categories WHERE CategoryName = @n AND CategoryId <> @id",
                    Db.P("@n", c.CategoryName), Db.P("@id", c.CategoryId)) > 0)
                throw new NoveException("A category named \"" + c.CategoryName + "\" already exists.");
            return Db.Run("UPDATE Categories SET CategoryName = @n WHERE CategoryId = @id",
                Db.P("@n", c.CategoryName), Db.P("@id", c.CategoryId)) > 0;
        }

        public override bool Delete(int id)
        {
            if (Db.ScalarInt("SELECT COUNT(*) FROM Products WHERE CategoryId = @id", Db.P("@id", id)) > 0)
                throw new NoveException("This category still has products, so it cannot be deleted.");
            return Db.Run("DELETE FROM Categories WHERE CategoryId = @id", Db.P("@id", id)) > 0;
        }
    }
}
