@echo off
setlocal
cd /d "%~dp0" || goto fail
where dotnet >nul 2>nul
if errorlevel 1 goto sdk
dotnet --version >nul 2>nul
if errorlevel 1 goto sdk
set "JOURNAL7_DEMO=1"
echo Checking journal logic and database operations in memory.
dotnet run --project ".\CheckJournal\CheckJournal.csproj"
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
echo Check the .NET 10 SDK and NuGet access.
pause
exit /b 1
