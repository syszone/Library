using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Library.Infrastructure.Data;

public static class DesignTimeConfig
{
    public static IConfigurationRoot BuildConfig()
        => new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(Path.Combine("..", "Library.Api", "appsettings.json"), optional: true)
            .AddEnvironmentVariables()
            .Build();
}

public class SqlServerDesignTimeFactory : IDesignTimeDbContextFactory<SqlServerAppDbContext>
{
    public SqlServerAppDbContext CreateDbContext(string[] args)
    {
        var cfg = DesignTimeConfig.BuildConfig();
        var cs = cfg.GetConnectionString("SqlServer")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True";
        var options = new DbContextOptionsBuilder<SqlServerAppDbContext>()
            .UseSqlServer(cs)
            .Options;
        return new SqlServerAppDbContext(options);
    }
}

public class SqliteDesignTimeFactory : IDesignTimeDbContextFactory<SqliteAppDbContext>
{
    public SqliteAppDbContext CreateDbContext(string[] args)
    {
        var cfg = DesignTimeConfig.BuildConfig();
        var cs = cfg.GetConnectionString("Sqlite") ?? "Data Source=library.db";
        var options = new DbContextOptionsBuilder<SqliteAppDbContext>()
            .UseSqlite(cs)
            .Options;
        return new SqliteAppDbContext(options);
    }
}
