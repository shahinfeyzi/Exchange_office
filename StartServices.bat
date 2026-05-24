@echo off
echo Starting Exchange Office Service Host...
echo.
echo NOTE: This script requires Administrator privileges to reserve the HTTP namespace.
echo If you see "Access is denied", right-click this file and select "Run as administrator"
echo.

:: Reserve the URL namespace (one-time setup)
netsh http add urlacl url=http://+:8733/ExchangeOffice/Service/ user=%USERNAME%

if errorlevel 1 (
    echo.
    echo Failed to reserve URL namespace. You may need to run as Administrator.
    echo Continuing anyway...
)

echo.
echo Starting Service Host...
start "" "%~dp0ExchangeOffice.ServiceHost\bin\Release\ExchangeOffice.ServiceHost.exe"

echo.
echo Waiting for service to start...
timeout /t 3 /nobreak

echo.
echo Starting Client...
start "" "%~dp0ExchangeOffice.Client\bin\Release\ExchangeOffice.Client.exe"

echo.
echo Both applications started. Keep the Service Host console window open.
pause
