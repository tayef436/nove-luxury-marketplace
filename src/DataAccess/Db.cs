using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Nove.DataAccess
{
    /// <summary>
    /// A small unit of database work. Wraps one SqlConnection and, optionally, one SqlTransaction.
    /// Every query in the application is parameterized and goes through this class.
    /// </summary>
    public sealed class DbSession : IDisposable
    {
        private readonly SqlConnection _con;
        private SqlTransaction _tx;

        public DbSession()
        {
            _con = new SqlConnection(Db.ConnectionString);
            _con.Open();
        }

        public void Begin() { _tx = _con.BeginTransaction(); }
        public void Commit() { if (_tx != null) { _tx.Commit(); _tx = null; } }
        public void Rollback() { if (_tx != null) { try { _tx.Rollback(); } catch (InvalidOperationException) { } _tx = null; } }

        private SqlCommand Cmd(string sql, SqlParameter[] ps)
        {
            var c = new SqlCommand(sql, _con, _tx);
            if (ps != null && ps.Length > 0) c.Parameters.AddRange(ps);
            return c;
        }

        public DataTable Table(string sql, params SqlParameter[] ps)
        {
            var dt = new DataTable();
            using (var cmd = Cmd(sql, ps))
            using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            return dt;
        }

        public int Run(string sql, params SqlParameter[] ps)
        {
            using (var cmd = Cmd(sql, ps)) return cmd.ExecuteNonQuery();
        }

        public object Scalar(string sql, params SqlParameter[] ps)
        {
            using (var cmd = Cmd(sql, ps))
            {
                object o = cmd.ExecuteScalar();
                return o == DBNull.Value ? null : o;
            }
        }

        public void Dispose()
        {
            Rollback();
            _con.Dispose();
        }
    }

    /// <summary>Static shortcuts for single statements (each one opens and closes its own connection).</summary>
    public static class Db
    {
        private static string _connectionString;

        /// <summary>Read from App.config (name "NoveDb"). No credentials live in the source code.</summary>
        public static string ConnectionString
        {
            get
            {
                if (_connectionString == null)
                {
                    ConnectionStringSettings s = ConfigurationManager.ConnectionStrings["NoveDb"];
                    if (s == null || string.IsNullOrWhiteSpace(s.ConnectionString))
                        throw new InvalidOperationException("Connection string 'NoveDb' is missing from App.config.");
                    _connectionString = s.ConnectionString;
                }
                return _connectionString;
            }
        }

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static DataTable Table(string sql, params SqlParameter[] ps)
        {
            using (var s = new DbSession()) return s.Table(sql, ps);
        }

        public static int Run(string sql, params SqlParameter[] ps)
        {
            using (var s = new DbSession()) return s.Run(sql, ps);
        }

        public static object Scalar(string sql, params SqlParameter[] ps)
        {
            using (var s = new DbSession()) return s.Scalar(sql, ps);
        }

        public static int ScalarInt(string sql, params SqlParameter[] ps)
        {
            object o = Scalar(sql, ps);
            return o == null ? 0 : Convert.ToInt32(o);
        }

        public static decimal ScalarDecimal(string sql, params SqlParameter[] ps)
        {
            object o = Scalar(sql, ps);
            return o == null ? 0m : Convert.ToDecimal(o);
        }

        /// <summary>True when the server can be reached (used by the start-up check).</summary>
        public static bool TryPing(out string error)
        {
            try { Scalar("SELECT 1"); error = null; return true; }
            catch (Exception ex) { error = ex.Message; return false; }
        }
    }

    /// <summary>A business-rule problem whose message is safe to show to the user as it is.</summary>
    public class NoveException : Exception
    {
        public NoveException(string message) : base(message) { }
    }
}
