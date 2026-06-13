@echo off
echo Starting EMRSystem...
echo.

if "%AES_ENCRYPTION_KEY%"=="" (
    set "AES_ENCRYPTION_KEY=<REDACTED_AES_ENCRYPTION_KEY>"
)

REM Check ASP.NET Core Web port before starting background services
call "%~dp0start-web.bat" --check-only
if errorlevel 1 (
    exit /b 1
)

REM Start Flask AI Service
echo [1/2] Starting Flask AI Service on port 5000...
start "Flask AI Service" cmd /k "cd src\EMRSystem.AI && venv\Scripts\python app.py"
timeout /t 3 /nobreak >nul

REM Start ASP.NET Core API
echo [2/2] Starting ASP.NET Core Web...
call "%~dp0start-web.bat" --skip-port-check
