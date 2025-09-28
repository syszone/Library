using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Library.Api.Services;

var builder = WebApplication.CreateBuilder(args);

var provider = builder.Configuration["DatabaseProvider"] ?? "SqlServer";

if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
{
    var cs = builder.Configuration.GetConnectionString("Sqlite") ?? "Data Source=library.db";
    builder.Services.AddDbContext<AppDbContext, SqliteAppDbContext>(opt => opt.UseSqlite(cs));
}
else
{
    var cs = builder.Configuration.GetConnectionString("SqlServer")
             ?? "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True";
    builder.Services.AddDbContext<AppDbContext, SqlServerAppDbContext>(opt => opt.UseSqlServer(cs));
}

builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ILoanService, LoanService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
