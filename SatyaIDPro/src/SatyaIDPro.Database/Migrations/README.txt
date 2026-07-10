Run from the solution root after installing .NET SDK:

  dotnet ef migrations add InitialCreate ^
    --project src\SatyaIDPro.Database ^
    --startup-project src\SatyaIDPro.Infrastructure ^
    --context SatyaDbContext

  dotnet ef database update ^
    --project src\SatyaIDPro.Database ^
    --startup-project src\SatyaIDPro.Infrastructure ^
    --context SatyaDbContext

The database file will be written to:
  %LOCALAPPDATA%\SatyaIDPro\SatyaIDPro.db
