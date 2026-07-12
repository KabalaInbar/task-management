@echo off
echo ====================================
echo  Starting Task Management Server
echo ====================================
echo.

cd /d C:\Projects\fullstack-app\server

echo Building server...
dotnet build
echo.

if %ERRORLEVEL% EQU 0 (
    echo Build successful! Starting server...
    echo.
    echo Server will run on: http://localhost:5000
    echo Swagger API: http://localhost:5000/swagger
    echo Data saved in: tasks.json
    echo.
    echo Press Ctrl+C to stop
    echo.
    dotnet run
) else (
    echo Build failed! Check errors above.
    pause
)
