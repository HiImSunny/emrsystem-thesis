# EMRSystem Startup Scripts

Quick start scripts for development.

## Windows

Double-click `start.bat` or run:
```cmd
start.bat
```

Opens 2 terminal windows:
1. Flask AI Service (port 5000)
2. ASP.NET Core API (port 5173)

## Linux/Mac

```bash
chmod +x start.sh
./start.sh
```

Press `Ctrl+C` to stop all services.

## Manual Start

### Flask AI Service
```bash
cd src/EMRSystem.AI
source venv/bin/activate  # Windows: venv\Scripts\activate
python app.py
```

### ASP.NET Core API
```bash
dotnet run --project src/EMRSystem.Web
```

## Endpoints

- **Flask AI**: http://localhost:5000
  - Health: GET /health
  - Predict: POST /api/predict
  
- **ASP.NET API**: http://localhost:5173
  - Swagger: http://localhost:5173/swagger
  - Auth: POST /api/auth/login
  - Medical Records: /api/medical-records
