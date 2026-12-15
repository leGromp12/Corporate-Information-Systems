@echo off
setlocal
cd /d "%~dp0" || goto fail
where dotnet >nul 2>nul
if errorlevel 1 goto fail
echo Running 27 SignalR checks using SQLite in memory. No SQL Server connection.
dotnet run --project ".\CheckSignalR\CheckSignalR.csproj"
if errorlevel 1 goto fail
pause
exit /b 0
:fail
echo See the message above. Check the .NET 10 runtime, a compatible SDK and NuGet.
pause
exit /b 1
