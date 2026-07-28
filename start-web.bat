@echo off
setlocal EnableExtensions EnableDelayedExpansion

set "PORT=5174"
set "PROJECT=src\EMRSystem.Web\EMRSystem.Web.csproj"
set "PROFILE=http"
set "CHECK_ONLY=0"
set "SKIP_PORT_CHECK=0"

if /i "%~1"=="--check-only" set "CHECK_ONLY=1"
if /i "%~1"=="--skip-port-check" set "SKIP_PORT_CHECK=1"

echo Starting EMRSystem Web...
echo.

if "%AES_ENCRYPTION_KEY%"=="" (
    set "AES_ENCRYPTION_KEY=<REDACTED_AES_ENCRYPTION_KEY>"
)

if "%SKIP_PORT_CHECK%"=="0" (
    set "PORT_PIDS= "
    for /f "tokens=5" %%P in ('netstat -ano ^| findstr /R /C:":%PORT% .*LISTENING"') do (
        echo !PORT_PIDS! | findstr /C:" %%P " >nul
        if errorlevel 1 set "PORT_PIDS=!PORT_PIDS!%%P "
    )

    if not "!PORT_PIDS!"==" " (
        echo Port %PORT% is already in use.
        echo.
        powershell -NoProfile -ExecutionPolicy Bypass -Command "$pids = '!PORT_PIDS!'.Split(' ', [System.StringSplitOptions]::RemoveEmptyEntries); foreach ($pidValue in $pids) { $proc = Get-Process -Id ([int]$pidValue) -ErrorAction SilentlyContinue; if ($proc) { Write-Host ('PID {0}: {1} - {2}' -f $proc.Id, $proc.ProcessName, $proc.Path) } else { Write-Host ('PID {0}: process not found' -f $pidValue) } }"
        echo.
        set /p "KILL_PROCESS=Stop the process using port %PORT% and continue? (Y/N): "

        if /i not "!KILL_PROCESS!"=="Y" (
            echo.
            echo Web start cancelled. Port %PORT% is still in use.
            pause
            exit /b 1
        )

        for %%P in (!PORT_PIDS!) do (
            echo Stopping PID %%P...
            taskkill /PID %%P /F >nul 2>&1
            if errorlevel 1 (
                echo Failed to stop PID %%P.
                pause
                exit /b 1
            )
        )

        timeout /t 2 /nobreak >nul
    )
)

if "%CHECK_ONLY%"=="1" (
    exit /b 0
)

echo.
echo Running web on http://localhost:%PORT%
echo.
dotnet run --project "%PROJECT%" --launch-profile "%PROFILE%"

echo.
echo Web process exited.
pause
