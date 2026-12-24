echo off
if "%1" == "" (
    echo no migration name
    exit /b 1
)
dotnet ef migrations add %1 \
  --project ../dotnet/HomeCentral.Data.SQLite/HomeCentral.Data.SQLite.csproj --Startup-project ..