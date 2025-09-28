# Library Management API

A small Web API for a library system. It manages books, members, and loans.  
Built with .NET 9 and Entity Framework Core 9.  
You can use SQL Server or SQLite. You can switch any time.

## Folder layout

```
Library/
  Library.sln
  Library.Api/
  Library.Domain/
  Library.Infrastructure/
  Library.Tests/
  README.md
```
- **Library.Api**: the web project you run
- **Library.Domain**: entity classes
- **Library.Infrastructure**: EF Core contexts and migrations
- **Library.Tests**: optional tests

## Requirements

- Visual Studio 2022 (latest) or .NET 9 SDK
- SQL Server LocalDB (if you want SQL Server)
- Nothing extra needed for SQLite

## Run the API

1. Open `Library.sln` in Visual Studio 2022
2. Right–click **Library.Api** → **Set as Startup Project**
3. Press **F5**
4. Swagger UI opens at `https://localhost:PORT/swagger`

If this is the first run on your machine, apply the database update once (see next section).

## Choose your database

Configure this in `Library.Api/appsettings.json`:

```json
{
  "DatabaseProvider": "SqlServer",  // or "Sqlite"
  "ConnectionStrings": {
    "SqlServer": "Server=(localdb)\\\\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True",
    "Sqlite": "Data Source=library.db"
  }
}
```

- Use **SqlServer** to store data in LocalDB
- Use **Sqlite** to store data in `library.db` next to the API

## Create/update the database (run once per provider)

Open a terminal **in the `Library` folder** (the one with `Library.sln`).  
Install the EF tool for .NET 9 (if you don’t have it already):

```powershell
dotnet tool install -g dotnet-ef --version 9.0.9
```

Then update for the provider you’re using:

**SQLite**

```powershell
dotnet ef database update -c SqliteAppDbContext -p .\Library.Infrastructure\Library.Infrastructure.csproj -s .\Library.Api\Library.Api.csproj
```

**SQL Server**

```powershell
dotnet ef database update -c SqlServerAppDbContext -p .\Library.Infrastructure\Library.Infrastructure.csproj -s .\Library.Api\Library.Api.csproj
```

You only need to run one of them. If you switch providers later, run the other command once.

## API endpoints

Base URL while running locally looks like `https://localhost:PORT`  
Swagger is at `/swagger`

### Books

**Create**  
`POST /api/books`

Body
```json
{
  "isbn": "9780000001234",
  "title": "Clean Architecture",
  "author": "Robert C. Martin",
  "totalCopies": 3
}
```

**List**  
`GET /api/books`

**Get by id**  
`GET /api/books/{id}`

**Update**  
`PUT /api/books/{id}`

Body
```json
{
  "isbn": "9780000001234",
  "title": "Clean Architecture (2nd ed.)",
  "author": "Robert C. Martin",
  "totalCopies": 4
}
```

**Delete**  
`DELETE /api/books/{id}`

Notes: ISBN must be unique. When totalCopies changes, availableCopies adjusts. Deleting a book is blocked if there are active loans for it.

### Members

**Create**  
`POST /api/members`

Body
```json
{
  "fullName": "Alice Example",
  "email": "alice@example.com"
}
```

**List**  
`GET /api/members`

**Get by id**  
`GET /api/members/{id}`

**Update**  
`PUT /api/members/{id}`

Body
```json
{
  "fullName": "Alice Example",
  "email": "alice@example.com",
  "isActive": true
}
```

**Delete**  
`DELETE /api/members/{id}`

Notes: Deleting a member is blocked if they have an active loan.

### Loans

**Checkout**  
`POST /api/loans/checkout`

Body
```json
{
  "bookId": 1,
  "memberId": 1
}
```

**Return**  
`POST /api/loans/return`

Body
```json
{
  "loanId": 1
}
```

**List** (with book and member info)  
`GET /api/loans`

**Get by id**  
`GET /api/loans/{id}`

Notes: Checkout reduces availableCopies. Return increases it. Default loan period is 14 days.

## Where to put this README

Place this file as `Library/README.md` (same folder as `Library.sln`).  
When you push the repo, include the whole `Library` folder:

```
Library/
  Library.sln
  Library.Api/
  Library.Domain/
  Library.Infrastructure/
  Library.Tests/
  README.md
```

## Push to GitHub

From inside the `Library` folder:

```powershell
git init
git add .
git commit -m "Library Management API (.NET 9) - SQL Server and SQLite"
git branch -M main
git remote add origin https://github.com/<your-username>/Library.git
git push -u origin main
```

## Troubleshooting

If a request fails with 500 on first run, check the chosen provider in `appsettings.json` and make sure you ran the matching `database update` command above.  
If you see a package version error, align all EF Core packages and the `dotnet-ef` tool to version 9.0.9, then `dotnet clean`, `dotnet restore`, `dotnet build`.
