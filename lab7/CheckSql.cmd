@echo off
setlocal
cd /d "%~dp0" || goto fail
where dotnet >nul 2>nul
if errorlevel 1 goto sdk
dotnet --version >nul 2>nul
if errorlevel 1 goto sdk
echo Reading all four tables from SQL Server. No changes will be made.
dotnet run --project ".\CheckJournal\CheckJournal.csproj" -- --sql-check
if errorlevel 1 goto fail
pause
exit /b 0
:sdk
echo Install the .NET 10 SDK x64 side-by-side with your current SDK.
echo See README.md for setup.
pause
exit /b 1
:fail
echo See the error above and README.md.
echo Check SQL Server, your database and the .NET 10 SDK.
pause
exit /b 1
