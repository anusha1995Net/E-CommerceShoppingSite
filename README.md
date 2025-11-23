# E-CommerceShoppingSite
E-Commerce site with .NetCore API, ReactJs, Docker and RabbitMq

# 🛍️ Shopping Site - Service-Oriented Architecture (SOA)

A modern e-commerce system built with microservices architecture using .NET Core 9 and React.

## 🏗️ Architecture Overview

This system implements a **Service-Oriented Architecture (SOA)** with event-driven communication using RabbitMQ.

```
┌─────────────────────────────────────────────────────────────┐
│                 Frontend (React + Vite)                      │
│                   http://localhost:5173                      │
└──────────┬────────────────────┬─────────────────────────────┘
           │                    │
           │ REST API           │ REST API
           ▼                    ▼
┌──────────────────┐   ┌──────────────────┐
│  Order Service   │   │ Inventory Service│
│  Port: 5001      │   │  Port: 5002      │
└────────┬─────────┘   └────────┬─────────┘
         │                      │
         │ Publish Events       │ Publish Events
         │                      │
         └──────────┬───────────┘
                    ▼
         ┌────────────────────┐
         │    RabbitMQ        │
         │   Port: 5672       │
         │   UI: 15672        │
         └──────────┬─────────┘
                    │
                    │ Subscribe to Events
                    ▼
         ┌────────────────────┐
         │ Notification       │
         │ Service            │
         │ Port: 5003         │
         └────────────────────┘
```

## 📦 Services

### 1. **Order Service** (Port 5001)
- Manages order creation and validation
- Publishes `OrderCreated` events to RabbitMQ
- Stores orders in database
- **Endpoints:**
  - `POST /api/orders` - Create new order
  - `GET /api/orders` - Get all orders
  - `GET /api/orders/{id}` - Get order by ID
  - `GET /health` - Health check

### 2. **Inventory Service** (Port 5002)
- Manages product inventory and stock levels
- Listens for `OrderCreated` events
- Checks stock availability and reduces inventory
- Publishes `InventoryUpdated` or `OutOfStock` events
- **Endpoints:**
  - `GET /api/inventory` - Get all products
  - `GET /api/inventory/{id}` - Get product by ID
  - `POST /api/inventory/check-availability` - Check stock
  - `PUT /api/inventory/{id}/stock` - Update stock (admin)
  - `GET /health` - Health check

### 3. **Notification Service** (Port 5003)
- Listens for `InventoryUpdated` and `OutOfStock` events
- Sends notifications (console logs for demo)
- Stores notification history
- **Endpoints:**
  - `GET /api/notifications` - Get all notifications
  - `GET /api/notifications/order/{orderId}` - Get notifications for order
  - `GET /api/notifications/stats` - Get notification statistics
  - `GET /health` - Health check

### 4. **Frontend (React + Vite)** (Port 5173)
- Modern React application with TypeScript
- View products and inventory levels
- Create orders
- Track order status in real-time
- Retry failed API requests automatically
- Display loading and error states

### 5. **RabbitMQ** (Ports 5672, 15672)
- Message broker for asynchronous communication
- Management UI at http://localhost:15672 (guest/guest)

## 🔄 Message Flow

### Successful Order Flow
```
1. User creates order in Frontend
   ↓
2. Frontend → POST /api/orders → Order Service
   ↓
3. Order Service validates and saves order
   ↓
4. Order Service publishes "OrderCreated" event → RabbitMQ
   ↓
5. Inventory Service receives "OrderCreated" event
   ↓
6. Inventory Service checks stock
   ↓
7. If in stock:
   - Reduces inventory
   - Publishes "InventoryUpdated" event → RabbitMQ
   ↓
8. Notification Service receives "InventoryUpdated"
   - Logs: "✅ Order #123 confirmed - Stock updated"
   - Stores notification
```

### Out of Stock Flow
```
1-6. Same as above
   ↓
7. If out of stock:
   - Publishes "OutOfStock" event → RabbitMQ
   ↓
8. Notification Service receives "OutOfStock"
   - Logs: "❌ Order #123 failed - Product out of stock"
   - Stores notification
```

## 🚀 Quick Start

### Prerequisites
- Docker Desktop installed and running
- Ports 5001, 5002, 5003, 5173, 5672, 15672 available

### Run with Docker Compose (Recommended)

```bash
# Clone the repository
cd c:/ProjectSources/ShoppingSite

# Start all services
docker-compose up --build
```

**Services will be available at:**
- Frontend: http://localhost:5173
- Order Service: http://localhost:5001/swagger
- Inventory Service: http://localhost:5002/swagger
- Notification Service: http://localhost:5003/swagger
- RabbitMQ Management: http://localhost:15672 (guest/guest)

### Run Locally (Development)

#### 1. Start RabbitMQ
```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

#### 2. Start Backend Services

**Terminal 1 - Order Service:**
```bash
cd Services/OrderService
dotnet run
```

**Terminal 2 - Inventory Service:**
```bash
cd Services/InventoryService
dotnet run
```

**Terminal 3 - Notification Service:**
```bash
cd Services/NotificationService
dotnet run
```

#### 3. Start Frontend

**Terminal 4 - React App:**
```bash
cd Shopping_Site
npm install
npm run dev
```

## 🧪 Testing the System

### 1. View Products
1. Open http://localhost:5173
2. Browse available products with real-time stock levels

### 2. Create an Order
1. Add products to cart
2. Go to cart and checkout
3. Order is created and sent to Order Service

### 3. Watch the Magic Happen! ✨
1. **Order Service** creates the order and publishes event
2. **Inventory Service** receives event, checks stock, and updates inventory
3. **Notification Service** receives event and logs notification
4. Check the console logs to see the event flow!

### 4. Track Orders
1. Click "Orders" in the navigation
2. View all your orders with real-time status
3. Click an order to see notifications

### 5. Test Out of Stock
1. Order a large quantity (e.g., 1000 units)
2. Watch the OutOfStock event flow
3. See the failure notification

## 📊 API Documentation

All services have Swagger documentation:
- Order Service: http://localhost:5001/swagger
- Inventory Service: http://localhost:5002/swagger
- Notification Service: http://localhost:5003/swagger

## 🔧 Technology Stack

### Backend
- **.NET 9.0** - Latest .NET framework
- **Entity Framework Core** - ORM with In-Memory database
- **RabbitMQ.Client** - Message broker client
- **Swagger/OpenAPI** - API documentation

### Frontend
- **React 18** - UI library
- **TypeScript** - Type safety
- **Vite** - Build tool
- **React Router** - Routing
- **Lucide React** - Icons

### Infrastructure
- **Docker** - Containerization
- **Docker Compose** - Multi-container orchestration
- **RabbitMQ** - Message broker
- **Nginx** - Web server (production)

## 🛡️ Fault Tolerance & Resilience

### Retry Mechanisms
- **Frontend**: Automatic retry with exponential backoff (3 retries)
- **Services**: RabbitMQ automatic recovery enabled
- **Messages**: Persistent messages with acknowledgments

### Error Handling
- Graceful degradation in frontend
- Comprehensive error logging
- Message requeuing on failure
- Health check endpoints

## 📁 Project Structure

```
ShoppingSite/
├── Services/
│   ├── Shared/
│   │   └── ShoppingSite.Shared.Messages/    # Shared event contracts
│   ├── OrderService/                         # Order microservice
│   ├── InventoryService/                     # Inventory microservice
│   └── NotificationService/                  # Notification microservice
├── Shopping_Site/                            # React frontend
├── docker-compose.yml                        # Docker orchestration
└── README.md                                 # This file
```

## 🔍 Monitoring

### RabbitMQ Management UI
- URL: http://localhost:15672
- Username: `guest`
- Password: `guest`
- View queues, exchanges, and message flow

### Service Health Checks
- Order Service: http://localhost:5001/health
- Inventory Service: http://localhost:5002/health
- Notification Service: http://localhost:5003/health

### Console Logs
Watch the console output to see:
- Order creation events
- Inventory updates
- Notification messages with color-coded output

## 🐛 Troubleshooting

### Services won't start
```bash
# Check if ports are available
netstat -ano | findstr "5001 5002 5003 5173 5672 15672"

# Stop and remove all containers
docker-compose down

# Rebuild and start
docker-compose up --build
```

### RabbitMQ connection issues
```bash
# Check RabbitMQ is running
docker ps | findstr rabbitmq

# Restart RabbitMQ
docker restart rabbitmq
```

### Frontend can't connect to services
- Ensure all backend services are running
- Check CORS is enabled (already configured)
- Verify service URLs in `Shopping_Site/src/services/api.ts`

## 📝 Sample Data

The Inventory Service comes pre-loaded with 10 products:
- 4 Men's Clothing items
- 4 Jewelry items
- 2 Electronics items

## 🎯 Features Implemented

✅ **Backend:**
- [x] Service-oriented architecture with 3 microservices
- [x] Event-driven communication with RabbitMQ
- [x] Message acknowledgments and retries
- [x] Persistent messages
- [x] Health check endpoints
- [x] Swagger documentation
- [x] CORS enabled
- [x] Comprehensive logging

✅ **Frontend:**
- [x] Product listing with real-time stock
- [x] Shopping cart functionality
- [x] Order creation
- [x] Order tracking page
- [x] Real-time notifications
- [x] Automatic retry on failures
- [x] Loading and error states
- [x] Responsive design

✅ **Infrastructure:**
- [x] Docker containerization
- [x] Docker Compose orchestration
- [x] RabbitMQ message broker
- [x] Health checks and dependencies

## 🚀 Future Enhancements

- [ ] Add authentication and authorization
- [ ] Implement payment processing
- [ ] Add email/SMS notifications
- [ ] Switch to persistent database (PostgreSQL/SQL Server)
- [ ] Add API Gateway
- [ ] Implement circuit breaker pattern
- [ ] Add distributed tracing (OpenTelemetry)
- [ ] Implement caching (Redis)
- [ ] Add admin dashboard for inventory management
- [ ] Deploy to cloud (Azure/AWS)

## 📄 License

This project is for educational purposes.

## 👨‍💻 Author

Built with ❤️ using .NET 9, React, and RabbitMQ

---

**Enjoy your microservices shopping experience! 🛍️**

