using System.Configuration;

namespace Supershop_Management
{
    /// <summary>
    /// One place for the database connection. Change the "SupershopDb" entry in App.config
    /// to point at your own SQL Server; every form reads it from here.
    /// </summary>
    internal static class Db
    {
        private const string Fallback = @"Data Source=.\SQLEXPRESS;Initial Catalog=Users;Integrated Security=True;";

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["SupershopDb"];
                return cs != null && !string.IsNullOrWhiteSpace(cs.ConnectionString) ? cs.ConnectionString : Fallback;
            }
        }
    }
}
