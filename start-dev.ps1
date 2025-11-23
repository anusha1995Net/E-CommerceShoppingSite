# Shopping Site SOA - Development Runner
Write-Host "Starting Services..." -ForegroundColor Cyan

# Start Order Service
Write-Host "Starting Order Service (Port 5001)..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --urls=http://localhost:5001" -WorkingDirectory "$PSScriptRoot\Shopping_Site_API\Services\OrderService"

# Start Inventory Service
Write-Host "Starting Inventory Service (Port 5002)..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --urls=http://localhost:5002" -WorkingDirectory "$PSScriptRoot\Shopping_Site_API\Services\InventoryService"

# Start Notification Service
Write-Host "Starting Notification Service (Port 5003)..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run --urls=http://localhost:5003" -WorkingDirectory "$PSScriptRoot\Shopping_Site_API\Services\NotificationService"

# Start Frontend
Write-Host "Starting Frontend (Port 5173)..." -ForegroundColor Yellow
Start-Process -FilePath "npm" -ArgumentList "run dev" -WorkingDirectory "$PSScriptRoot\Shopping_Site"

Write-Host "Services started! Check the opened windows." -ForegroundColor Green
