@echo off
setlocal
cd /d "%~dp0" || goto fail
where dotnet >nul 2>nul
if errorlevel 1 goto sdk
dotnet --version >nul 2>nul
if errorlevel 1 goto sdk
set "JOURNAL7_DEMO=1"
echo Windows journal - temporary SQLite data. No SQL Server connection.
dotnet run --project ".\StudentPerformanceMaui\StudentPerformanceMaui.csproj" --framework net10.0-windows10.0.19041.0 --runtime win-x64
if errorlevel 1 goto fail
exit /b 0
:sdk
echo Install the .NET 10 SDK x64 side-by-side with your current SDK.
echo See README.md for setup.
pause
exit /b 1
:fail
echo See the error above and README.md.
echo Check Visual Studio Installer and the .NET MAUI workload for Windows.
pause
exit /b 1
