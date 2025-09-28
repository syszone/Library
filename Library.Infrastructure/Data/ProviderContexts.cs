using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Data;

// SQL Server context
public class SqlServerAppDbContext : AppDbContext
{
    public SqlServerAppDbContext(DbContextOptions<SqlServerAppDbContext> options) : base(options) { }
}

// SQLite context
public class SqliteAppDbContext : AppDbContext
{
    public SqliteAppDbContext(DbContextOptions<SqliteAppDbContext> options) : base(options) { }
}
