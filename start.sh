#!/bin/bash

echo "Starting EMRSystem..."
echo ""

# Start Flask AI Service
echo "[1/2] Starting Flask AI Service on port 5000..."
cd src/EMRSystem.AI
source venv/bin/activate
python app.py &
FLASK_PID=$!
cd ../..

sleep 3

# Start ASP.NET Core API
echo "[2/2] Starting ASP.NET Core API..."
dotnet run --project src/EMRSystem.Web &
DOTNET_PID=$!

echo ""
echo "========================================"
echo "EMRSystem Started!"
echo "========================================"
echo "Flask AI:  http://localhost:5000"
echo "ASP.NET:   http://localhost:5173"
echo "Swagger:   http://localhost:5173/swagger"
echo "========================================"
echo ""
echo "Press Ctrl+C to stop all services"

# Wait for Ctrl+C
trap "kill $FLASK_PID $DOTNET_PID; exit" INT
wait
