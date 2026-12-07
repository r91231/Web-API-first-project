using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace Tests
{
    /// <summary>
    /// Creates a throwaway SQL Server database with a unique name for one test
    /// and drops it when the test finishes.
    /// </summary>
    public class DatabaseFixture : IDisposable
    {
        private const string ServerName = "DESKTOP-JC2M436";

        private readonly string _connectionString;

        public DatabaseFixture()
        {
            DatabaseName = $"StoreDB_Test_{Guid.NewGuid():N}";
            _connectionString = BuildConnectionString(DatabaseName);

            using var context = CreateContext();
            context.Database.EnsureCreated();
        }

        public string DatabaseName { get; }

        public StoreDBContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<StoreDBContext>()
                .UseSqlServer(_connectionString)
                .Options;

            return new StoreDBContext(options);
        }

        public void Dispose()
        {
            using var context = CreateContext();
            context.Database.EnsureDeleted();
        }

        private static string BuildConnectionString(string databaseName)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = ServerName,
                InitialCatalog = databaseName,
                IntegratedSecurity = true,
                TrustServerCertificate = true
            };

            return builder.ConnectionString;
        }
    }
}
