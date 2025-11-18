using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace MiniKafeMVC.Data
{
    public class KafeContextFactory : IDesignTimeDbContextFactory<CafeContext>
    {
        public CafeContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var builder = new DbContextOptionsBuilder<CafeContext>();
            builder.UseSqlite(connectionString);

            return new CafeContext(builder.Options);
        }
    }
}