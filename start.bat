@echo off
echo Starting EMRSystem...
echo.

if "%AES_ENCRYPTION_KEY%"=="" (
    set "AES_ENCRYPTION_KEY=<REDACTED_AES_ENCRYPTION_KEY>"
)

REM Start Flask AI Service
echo [1/2] Starting Flask AI Service on port 5000...
start "Flask AI Service" cmd /k "cd src\EMRSystem.AI && venv\Scripts\python app.py"
timeout /t 3 /nobreak >nul

REM Start ASP.NET Core API
echo [2/2] Starting ASP.NET Core API on port 5173...
start "ASP.NET Core API" cmd /k "set AES_ENCRYPTION_KEY=%AES_ENCRYPTION_KEY% && dotnet watch --project src\EMRSystem.Web"

echo.
echo ========================================
echo EMRSystem Started!
echo ========================================
echo Flask AI:  http://localhost:5000
echo ASP.NET:   http://localhost:5173
echo Swagger:   http://localhost:5173/swagger
echo ========================================
echo.
echo Press any key to exit (services will keep running)...
pause >nul
