@echo off
setlocal
cd /d "%~dp0" || goto fail
where dotnet >nul 2>nul
if errorlevel 1 goto sdk
dotnet --version >nul 2>nul
if errorlevel 1 goto sdk
set "JOURNAL7_DEMO=1"
echo UI preview only. Open http://localhost:5188 when ready. Press Ctrl+C to stop.
dotnet run --project ".\CheckJournal\CheckJournal.csproj" -- --preview
if errorlevel 1 goto fail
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
