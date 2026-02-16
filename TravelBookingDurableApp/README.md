# Travel Booking Durable Functions - Portfolio Project

> A production-ready Azure Durable Functions application demonstrating the SAGA pattern, Actor model, and Vertical Slice Architecture using .NET 10

[![.NET Version](https://img.shields.io/badge/.NET-10.0-purple)](https://dotnet.microsoft.com/)
[![Azure Functions](https://img.shields.io/badge/Azure%20Functions-v4-blue)](https://azure.microsoft.com/services/functions/)
[![Tests](https://img.shields.io/badge/tests-20%20passed-brightgreen)](tests/)
[![Architecture](https://img.shields.io/badge/architecture-vertical%20slice-orange)](docs/ARCHITECTURE_DIAGRAM.md)

---

## 🎯 Project Highlights

This portfolio project showcases enterprise-grade distributed system patterns:

- **SAGA Pattern** - Automatic compensation (rollback) on booking failures
- **Actor Pattern** - Durable Entities preventing flight overbooking via distributed mutex
- **Vertical Slice Architecture** - Feature-based organization for maintainability
- **SOLID Principles** - Clean, testable, and extensible code
- **Comprehensive Testing** - 20 xUnit tests with 100% pass rate

### Business Scenario

Coordinates flight and hotel bookings as a distributed transaction. When hotel booking fails after flight booking succeeds, the system automatically cancels the flight and releases the reserved seat.

---

## 🚀 Quick Start

```powershell
# 1. Start storage emulator
azurite --silent --location ./azurite

# 2. Run the application
cd src/TravelBooking.FunctionApp
func start --port 7071

# 3. Test the API
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "user123",
    "flightNumber": "AA100",
    "travelDate": "2026-06-15T10:00:00Z",
    "destination": "Paris",
    "amount": 1500.00,
    "hotelId": "HOTEL-PARIS-01"
  }'
```

**Response:** `202 Accepted` with orchestration status URLs

---

## 📚 Documentation

### Complete Guides

🚀 **[Local Setup Guide](docs/LOCAL_SETUP.md)** - ⭐ **START HERE** - Run on your machine  
📖 **[Full Documentation](docs/README.md)** - Comprehensive project documentation  
🏗️ **[Architecture Diagrams](docs/ARCHITECTURE_DIAGRAM.md)** - 11 Mermaid diagrams  
🐛 **[Running & Debugging Guide](docs/RUNNING_AND_DEBUGGING.md)** - Advanced debugging  
🔍 **[Debugging in Cursor/VS Code](docs/DEBUGGING_GUIDE.md)** - ⭐ **NEW** - Step-by-step debugging  
📦 **[Deployment Instructions](docs/DEPLOYMENT_INSTRUCTIONS.md)** - GitHub push guide  

---

## 🏗️ Architecture Overview

```
HTTP Client → Start Booking → Orchestrator (SAGA)
                                   ↓
                    ┌──────────────┴──────────────┐
                    ↓                             ↓
            FlightEntity                   BookFlightActivity
            (Reserve Seat)                       ↓
                    ↓                      BookHotelActivity
                    ↓                             ↓
            [Automatic Compensation       ProcessPayment
             if hotel fails]                     ↓
                    ↓                       [Success!]
            ReleaseSeat + CancelFlight
```

See [detailed diagrams](docs/ARCHITECTURE_DIAGRAM.md) for complete visualization.

---

## 📁 Project Structure

```
TravelBookingDurableApp/
├── docs/                           # 📚 All documentation
│   ├── README.md                   # Full project guide
│   ├── LOCAL_SETUP.md              # Quick start setup
│   ├── ARCHITECTURE_DIAGRAM.md     # Mermaid diagrams
│   ├── RUNNING_AND_DEBUGGING.md    # How to run/debug
│   ├── DEBUGGING_GUIDE.md          # Cursor/VS Code debugging
│   └── DEPLOYMENT_INSTRUCTIONS.md  # GitHub deployment
│
├── src/
│   └── TravelBooking.FunctionApp/
│       └── Features/Booking/       # 🎯 Vertical Slice
│           ├── Models/             # DTOs
│           ├── Orchestrators/      # SAGA workflow
│           ├── Activities/         # Business logic
│           ├── Entities/           # Actor pattern (FlightEntity)
│           └── Clients/            # HTTP triggers
│
└── tests/
    └── TravelBooking.Tests/        # ✅ 20 unit tests
```

---

## 🧪 Test Results

```bash
Passed! - Failed: 0, Passed: 20, Skipped: 0, Total: 20
```

**Test Coverage:**
- ✅ Model validation logic
- ✅ Entity concurrency control
- ✅ State management
- ✅ Edge cases and error handling

---

## 🛠️ Technologies

| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 10.0 | Runtime |
| Azure Functions | v4 | Serverless platform |
| Durable Task Framework | 1.1.5 | Orchestration |
| xUnit | Latest | Unit testing |
| Moq | 4.20.70 | Mocking framework |
| Azurite | Latest | Local storage emulator |

---

## 🎯 Key Features

### SAGA Pattern Implementation
Handles distributed transactions with automatic compensation:
- ✅ Flight booking → Hotel booking → Payment
- ✅ On failure: Cancel flight + Release seat + Refund

### Durable Entities (Actor Pattern)
Thread-safe seat inventory management:
- ✅ Prevents double-booking
- ✅ Serializes concurrent requests automatically
- ✅ Acts as distributed mutex

### Retry Policies
Exponential backoff for resilience:
- ✅ 3 attempts per activity
- ✅ 5s → 10s → 20s delays
- ✅ Configurable per operation

---

## 📊 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/bookings` | Start new booking |
| GET | `/api/bookings` | List all bookings |
| GET | `/api/bookings/{id}` | Get booking status |
| DELETE | `/api/bookings/{id}` | Cancel booking |

See [Running & Debugging Guide](docs/RUNNING_AND_DEBUGGING.md) for detailed API examples.

---

## 🎓 Learning Outcomes

This project demonstrates:

1. ✅ **Distributed Patterns**: SAGA (compensation), Actor (concurrency)
2. ✅ **Azure Expertise**: Durable Functions, Entities, Storage integration
3. ✅ **Clean Architecture**: Vertical Slice, feature-based organization
4. ✅ **SOLID Principles**: SRP, DIP, ISP applied throughout
5. ✅ **Testing Excellence**: Unit tests with mocking and 100% pass rate
6. ✅ **Professional Documentation**: Comprehensive guides with diagrams

---

## 🚀 Getting Started

### Prerequisites
- .NET 10 SDK
- Azure Functions Core Tools v4
- Azurite (storage emulator)

### Installation
```powershell
# Install tools
npm install -g azure-functions-core-tools@4
npm install -g azurite

# Restore dependencies
dotnet restore

# Run tests
dotnet test
```

See **[Running & Debugging Guide](docs/RUNNING_AND_DEBUGGING.md)** for complete instructions.

---

## 🤝 Contributing

This is a portfolio project demonstrating best practices. Suggestions welcome!

---

## 📄 License

MIT License - For educational and portfolio purposes

---

## 👤 Author

**Portfolio Project** showcasing:
- Azure Durable Functions expertise
- Enterprise pattern implementation
- Clean code principles
- Professional documentation

---

## 📞 Contact

Questions about this implementation? Check the [documentation](docs/) or open an issue.

---

**Built with .NET 10 | Azure Durable Functions | Vertical Slice Architecture**

🔗 [Full Documentation](docs/README.md) | 🏗️ [Architecture Diagrams](docs/ARCHITECTURE_DIAGRAM.md) | ▶️ [Run Instructions](docs/RUNNING_AND_DEBUGGING.md)
