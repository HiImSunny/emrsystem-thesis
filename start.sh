#!/usr/bin/env bash
set -euo pipefail

WEB_PORT=5174
WEB_PROJECT="src/EMRSystem.Web/EMRSystem.Web.csproj"
WEB_PROFILE="http"
AI_DIR="src/EMRSystem.AI"
DEFAULT_AES_KEY="<REDACTED_AES_ENCRYPTION_KEY>"

export AES_ENCRYPTION_KEY="${AES_ENCRYPTION_KEY:-$DEFAULT_AES_KEY}"

find_dotnet() {
    if command -v dotnet >/dev/null 2>&1; then
        command -v dotnet
        return
    fi

    if command -v dotnet.exe >/dev/null 2>&1; then
        command -v dotnet.exe
        return
    fi
}

find_listening_pids() {
    local port="$1"

    if command -v powershell.exe >/dev/null 2>&1; then
        powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "\$port = $port; netstat -ano | Select-String (':' + \$port + '\s+.*LISTENING') | ForEach-Object { if (\$_.Line -match '\s+(\d+)\s*$') { \$Matches[1] } } | Sort-Object -Unique" < /dev/null \
            | tr -d '\r'
        return
    fi

    if command -v lsof >/dev/null 2>&1; then
        lsof -tiTCP:"$port" -sTCP:LISTEN 2>/dev/null | sort -u
        return
    fi

    if command -v ss >/dev/null 2>&1; then
        ss -ltnp 2>/dev/null \
            | awk -v port=":$port" '$4 ~ port"$" { print $NF }' \
            | sed -n 's/.*pid=\([0-9][0-9]*\).*/\1/p' \
            | sort -u
        return
    fi

    if command -v netstat >/dev/null 2>&1; then
        netstat -ano 2>/dev/null \
            | awk -v port=":$port" '$1 == "TCP" && $2 ~ port"$" && $4 == "LISTENING" { print $5 }' \
            | sort -u

        netstat -ltnp 2>/dev/null \
            | awk -v port=":$port" '$4 ~ port"$" { split($7, p, "/"); if (p[1] ~ /^[0-9]+$/) print p[1] }' \
            | sort -u
    fi
}

describe_pid() {
    local pid="$1"
    if command -v powershell.exe >/dev/null 2>&1; then
        powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "\$pidValue = [int]$pid; \$proc = Get-Process -Id \$pidValue -ErrorAction SilentlyContinue; if (\$proc) { 'PID {0}: {1} - {2}' -f \$proc.Id, \$proc.ProcessName, \$proc.Path } else { 'PID {0}: process not found' -f \$pidValue }" < /dev/null \
            | tr -d '\r'
        return
    fi

    if command -v ps >/dev/null 2>&1; then
        ps -p "$pid" -o pid=,comm=,args= 2>/dev/null || echo "PID $pid"
    else
        echo "PID $pid"
    fi
}

stop_pid() {
    local pid="$1"
    local force="${2:-false}"

    if command -v powershell.exe >/dev/null 2>&1; then
        if [ "$force" = "true" ]; then
            powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Stop-Process -Id ([int]$pid) -Force -ErrorAction SilentlyContinue" < /dev/null >/dev/null 2>&1 || true
        else
            powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Stop-Process -Id ([int]$pid) -ErrorAction SilentlyContinue" < /dev/null >/dev/null 2>&1 || true
        fi
        return
    fi

    if [ "$force" = "true" ]; then
        kill -9 "$pid" 2>/dev/null || true
    else
        kill "$pid" 2>/dev/null || true
    fi
}

confirm_free_web_port() {
    mapfile -t port_pids < <(find_listening_pids "$WEB_PORT")

    if [ "${#port_pids[@]}" -eq 0 ]; then
        return 0
    fi

    echo "Port $WEB_PORT is already in use."
    echo ""
    for pid in "${port_pids[@]}"; do
        describe_pid "$pid"
    done
    echo ""

    read -r -p "Stop the process using port $WEB_PORT and continue? (Y/N): " answer
    case "$answer" in
        [Yy])
            for pid in "${port_pids[@]}"; do
                echo "Stopping PID $pid..."
                stop_pid "$pid"
            done
            sleep 2
            mapfile -t remaining_pids < <(find_listening_pids "$WEB_PORT")
            if [ "${#remaining_pids[@]}" -gt 0 ]; then
                for pid in "${remaining_pids[@]}"; do
                    echo "Force stopping PID $pid..."
                    stop_pid "$pid" true
                done
                sleep 1
            fi
            ;;
        *)
            echo ""
            echo "Web start cancelled. Port $WEB_PORT is still in use."
            exit 1
            ;;
    esac
}

start_ai_service() {
    echo "[1/2] Starting Flask AI Service on port 5000..."

    if [ ! -d "$AI_DIR" ]; then
        echo "AI service directory not found: $AI_DIR"
        return 1
    fi

    (
        cd "$AI_DIR"

        if [ -f "venv/bin/activate" ]; then
            source "venv/bin/activate"
            python app.py
        elif [ -f "venv/Scripts/python.exe" ]; then
            "venv/Scripts/python.exe" app.py
        else
            python app.py
        fi
    ) &
    AI_PID=$!
}

cleanup() {
    if [ "${AI_PID:-}" ]; then
        kill "$AI_PID" 2>/dev/null || true
    fi
    if [ "${WEB_PID:-}" ]; then
        kill "$WEB_PID" 2>/dev/null || true
    fi
}

trap cleanup INT TERM EXIT

echo "Starting EMRSystem..."
echo ""

DOTNET_CMD="$(find_dotnet || true)"
if [ -z "$DOTNET_CMD" ]; then
    echo "dotnet was not found in PATH."
    exit 1
fi

confirm_free_web_port
start_ai_service

sleep 3

echo "[2/2] Starting ASP.NET Core Web on port $WEB_PORT..."
"$DOTNET_CMD" run --project "$WEB_PROJECT" --launch-profile "$WEB_PROFILE" &
WEB_PID=$!

echo ""
echo "========================================"
echo "EMRSystem Started!"
echo "========================================"
echo "Flask AI:  http://localhost:5000"
echo "ASP.NET:   http://localhost:$WEB_PORT"
echo "Swagger:   http://localhost:$WEB_PORT/swagger"
echo "========================================"
echo ""
echo "Press Ctrl+C to stop all services"

wait "$WEB_PID"
