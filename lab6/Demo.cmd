@echo off
setlocal
cd /d "%~dp0" || goto fail
where dotnet >nul 2>nul
if errorlevel 1 goto fail
echo Demo with temporary data. Open http://localhost:5187 in two tabs after startup.
dotnet run --project ".\CheckSignalR\CheckSignalR.csproj" -- --demo
if errorlevel 1 goto fail
exit /b 0
:fail
echo See the message above. Check the .NET 10 runtime, a compatible SDK and NuGet.
pause
exit /b 1
