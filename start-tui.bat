@echo off
cd /d "%~dp0"

if "%AES_ENCRYPTION_KEY%"=="" (
    set "AES_ENCRYPTION_KEY=<REDACTED_AES_ENCRYPTION_KEY>"
)

echo Starting EMRSystem TUI...
echo.
echo Keyboard shortcuts:
echo   Tab / Left/Right - switch focus between panes
echo   r                - restart the focused service
echo   z                - toggle zoom (full-screen focused pane)
echo   q / Ctrl+C       - quit (stops both services)
echo.

python emr-tui.py
pause