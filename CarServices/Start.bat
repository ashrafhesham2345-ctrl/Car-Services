@echo off
title Car Services
cd /d "%~dp0"

where dotnet >nul 2>nul
if errorlevel 1 (
  echo.
  echo  .NET 8 SDK is not installed on this PC.
  echo  Download it here: https://dotnet.microsoft.com/download/dotnet/8.0
  echo  Install it, then double-click Start.bat again.
  echo.
  pause
  exit /b
)

echo.
echo  Starting Car Services... the browser will open on http://localhost:5080
echo  Keep this window open. Press Ctrl+C to stop the server.
echo.
dotnet run --urls http://localhost:5080
pause
