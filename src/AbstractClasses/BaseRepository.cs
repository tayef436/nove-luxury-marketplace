using System.Collections.Generic;
using System.Data;
using Nove.DataAccess;
using Nove.Interfaces;

namespace Nove.AbstractClasses
{
    /// <summary>
    /// ABSTRACTION + INHERITANCE: shared "read" logic for every entity repository.
    /// A concrete repository only says WHAT to select (SelectSql / KeyColumn), how to turn a row into an
    /// object (Map) and how to write (Add / Update / Delete).
    /// </summary>
    public abstract class BaseRepository<T> : IRepository<T> where T : class
    {
        protected abstract string SelectSql { get; }
        protected abstract string KeyColumn { get; }
        protected virtual string OrderBy { get { return ""; } }
        protected abstract T Map(DataRow row);

        public virtual IList<T> GetAll()
        {
            DataTable dt = Db.Table(SelectSql + " " + OrderBy);
            return MapAll(dt);
        }

        public virtual T GetById(int id)
        {
            DataTable dt = Db.Table(SelectSql + " WHERE " + KeyColumn + " = @id", Db.P("@id", id));
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        protected IList<T> MapAll(DataTable dt)
        {
            var list = new List<T>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public abstract int Add(T entity);
        public abstract bool Update(T entity);
        public abstract bool Delete(int id);

        // ---- small helpers for the mappers ----
        protected static string Str(DataRow r, string col) { return r[col] == System.DBNull.Value ? null : r[col].ToString(); }
        protected static int Int(DataRow r, string col) { return r[col] == System.DBNull.Value ? 0 : System.Convert.ToInt32(r[col]); }
        protected static decimal Dec(DataRow r, string col) { return r[col] == System.DBNull.Value ? 0m : System.Convert.ToDecimal(r[col]); }
        protected static System.DateTime Date(DataRow r, string col) { return r[col] == System.DBNull.Value ? System.DateTime.MinValue : System.Convert.ToDateTime(r[col]); }
    }
}
