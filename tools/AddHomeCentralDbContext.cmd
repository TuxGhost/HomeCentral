echo off
if "%1" = "" (
    echo parameter omschrijving missing
    exit /b 1
)
dotnet ef migrations add %1 --project ../dotnet/HomeCentral.Data.SQLite/HomeCentral.Data.SQLite.csproj --startup-project ../dotnet/HomeCentral/HomeCentral.csproj --context HomeCentralDbContext --output-dir migrations/HomeCentral --framework net10.0