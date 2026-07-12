@echo off
echo ====================================
echo  Starting Task Management Client
echo ====================================
echo.

cd /d C:\Projects\fullstack-app\client

echo Installing dependencies (may take a few minutes)...
echo.

call npm install --legacy-peer-deps

if %ERRORLEVEL% EQU 0 (
    echo.
    echo Dependencies installed! Starting Angular...
    echo.
    echo Client will run on: http://localhost:4200
    echo.
    echo Press Ctrl+C to stop
    echo.
    call npm start
) else (
    echo npm install failed! Check errors above.
    pause
)
