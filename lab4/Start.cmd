@echo off
setlocal
cd /d "%~dp0StudentPerformanceRazor" || goto fail
dotnet restore
if errorlevel 1 goto fail
dotnet build --no-restore
if errorlevel 1 goto fail
echo Open http://localhost:5184/ when the server starts. Press Ctrl+C to stop.
dotnet run --no-build --launch-profile StudentPerformanceRazor
if errorlevel 1 goto fail
exit /b 0
:fail
echo Check the errors above. This project targets .NET 10.
pause
exit /b 1
