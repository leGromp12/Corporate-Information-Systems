@echo off
setlocal
cd /d "%~dp0StudentPerformanceMVC"
dotnet restore
if errorlevel 1 goto fail
dotnet build --no-restore
if errorlevel 1 goto fail
echo Open http://localhost:5183/ after the server starts. Ctrl+C to stop.
dotnet run --no-build --launch-profile StudentPerformanceMVC
if not errorlevel 1 exit /b 0
:fail
echo Check the error above and your .NET 10 SDK installation.
pause
exit /b 1
