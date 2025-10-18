using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace IdentityServer.Data
{
    public class IdentityDbContextFactory : IDesignTimeDbContextFactory<IdentityDbContext>
    {
        public IdentityDbContext CreateDbContext(string[] args)
        {
            // Get the path to the IdentityServerApi project (startup project)
            var startupProjectPath = Path.Combine(Directory.GetCurrentDirectory(), "..\\IdentityServerApi");

            // Build configuration
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(startupProjectPath) // Set base path to the startup project
                .AddJsonFile("appsettings.json")
                .Build();

            // Get connection string
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var builder = new DbContextOptionsBuilder<IdentityDbContext>();
            builder.UseSqlServer(connectionString);

            return new IdentityDbContext(builder.Options);
        }
    }
}
