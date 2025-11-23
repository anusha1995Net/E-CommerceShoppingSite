@echo off
echo 🚀 Starting Shopping Site Microservices...
echo.

echo 📦 Checking RabbitMQ...
docker ps --filter "name=rabbitmq" --format "{{.Names}}" | findstr "rabbitmq" > nul
if %errorlevel% neq 0 (
    echo Starting RabbitMQ container...
    docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
    echo Waiting for RabbitMQ to start...
    timeout /t 10
) else (
    echo ✅ RabbitMQ is running
)
echo.

echo 📦 Starting Order Service (Port 5001)...
start "Order Service" /D "Shopping_Site_API\Services\OrderService" dotnet run --urls=http://localhost:5001
timeout /t 3 > nul

echo 📦 Starting Inventory Service (Port 5002)...
start "Inventory Service" /D "Shopping_Site_API\Services\InventoryService" dotnet run --urls=http://localhost:5002
timeout /t 3 > nul

echo 📦 Starting Notification Service (Port 5003)...
start "Notification Service" /D "Shopping_Site_API\Services\NotificationService" dotnet run --urls=http://localhost:5003
timeout /t 3 > nul

echo 🎨 Starting React Frontend (Port 5173)...
start "React Frontend" /D "Shopping_Site" npm run dev

echo.
echo ============================================================
echo ✅ All services are starting!
echo ============================================================
echo.
echo 🌐 Service URLs:
echo   Frontend:              http://localhost:5173
echo   Order Service:         http://localhost:5001/swagger
echo   Inventory Service:     http://localhost:5002/swagger
echo   Notification Service:  http://localhost:5003/swagger
echo   RabbitMQ Management:   http://localhost:15672 (guest/guest)
echo.
echo 📝 Note: Services will open in separate windows
echo Press Ctrl+C in each window to stop the services
echo.
pause
