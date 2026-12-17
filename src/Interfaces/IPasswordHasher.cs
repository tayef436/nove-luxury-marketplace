namespace Nove.Interfaces
{
    public interface IPasswordHasher
    {
        /// <summary>Returns the 64-character UPPERCASE hex SHA-256 of the password (same format the SQL seed data uses).</summary>
        string Hash(string password);
    }
}
