@echo off
setlocal
cd /d "%~dp0StudentPerformanceBlazor" || goto fail
dotnet restore
if errorlevel 1 goto fail
dotnet build --no-restore
if errorlevel 1 goto fail
echo Open http://localhost:5185/ once the server is listening. Press Ctrl+C to stop.
dotnet run --no-build --launch-profile StudentPerformanceBlazor
if errorlevel 1 goto fail
exit /b 0
:fail
echo Check the preceding error. This project targets .NET 10.
pause
exit /b 1
