using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Repositories;

namespace TestProject
{
    public class DatabaseFixture : IDisposable
    {
        public StoreDBContext Context { get; }

        public DatabaseFixture()
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.test.json")
                .Build();

            // Each test class gets its own database, so classes can run in parallel.
            var connectionString = new SqlConnectionStringBuilder(configuration.GetConnectionString("TestDb"))
            {
                InitialCatalog = $"test_db_{Guid.NewGuid():N}"
            }.ConnectionString;

            var options = new DbContextOptionsBuilder<StoreDBContext>()
                .UseSqlServer(connectionString)
                .Options;

            Context = new StoreDBContext(options);
            Context.Database.EnsureCreated();
        }

        public void Dispose()
        {
            Context.Database.EnsureDeleted();
            Context.Dispose();
        }
    }
}
