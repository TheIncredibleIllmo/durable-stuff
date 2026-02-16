# Quick Reference - Azure Durable Functions Interview Prep

## 🚀 Essential Commands

### Terraform Workflow
```bash
# Install Terraform (Windows)
winget install Hashicorp.Terraform

# Terraform deployment sequence
terraform init
terraform validate        # ALWAYS run before plan
terraform plan -out=tfplan
terraform apply -auto-approve
terraform output azure_portal_url  # Get portal link
```

### Local Development
```bash
# Start Azurite (Storage Emulator)
azurite --silent --location c:\azurite

# Run Function App locally
cd src/TravelBooking
func start

# Test booking
curl -X POST http://localhost:7071/api/StartBooking \
  -H "Content-Type: application/json" \
  -d '{"userId":"user123","flightNumber":"AA100","travelDate":"2026-06-15T10:00:00Z","destination":"Paris","amount":1500.00,"hotelId":"HOTEL-01"}'
```

### Azure CLI
```bash
# Login and set subscription
az login
az account set --subscription "<SUBSCRIPTION_ID>"

# Deploy function app
func azure functionapp publish func-travel-booking-dev

# View logs
az monitor app-insights events show --app appi-travel-booking-dev --type traces
```

---

## 📊 Architecture at a Glance

```
HTTP Client → StartBooking → BookTripOrchestrator
                                  ↓
                    ┌─────────────┴──────────────┐
                    ↓                            ↓
            FlightEntity.ReserveSeat     BookFlightActivity
                    ↓                            ↓
              (Success/Fail)             BookHotelActivity
                    ↓                            ↓
                    └──────→ [SAGA COMPENSATION] ←──────┘
                             (if hotel fails)
                             ↓
                      CancelFlightActivity
                      FlightEntity.ReleaseSeat
```

---

## 💡 Interview Talking Points (30-second versions)

### What are Durable Functions?
"Durable Functions extend Azure Functions with stateful workflows in a serverless environment. They use event sourcing to persist execution state in Azure Storage, allowing orchestrations to pause, resume, and survive restarts while maintaining exactly-once semantics."

### Why SAGA Pattern?
"I implemented the SAGA pattern to handle distributed transactions across flight and hotel bookings. If any step fails after successful prior steps, compensation logic automatically reverts those actions—like canceling flights and releasing reserved seats—ensuring data consistency without distributed locks."

### How do Entities prevent overbooking?
"Durable Entities implement the Actor pattern with automatic serialization. Each flight entity processes seat reservations one at a time, acting as a distributed mutex. Even with 1000 concurrent requests, the runtime queues operations and executes them serially, guaranteeing no double-booking."

### Why Terraform over Bicep?
"I chose Terraform for its multi-cloud portability and mature state management. The remote backend with state locking prevents concurrent modifications, and modular design allows reusability across environments. For Azure-specific projects, I acknowledge Bicep's simpler syntax and native integration."

### CI/CD Strategy?
"My pipeline has three stages: Build with unit tests, Terraform infrastructure deployment with validation, and Function App deployment. I use GitHub Actions environments for approval gates and implement blue-green deployments via slots for zero-downtime releases."

---

## 🎯 Key Patterns & Concepts

| Pattern | Description | When to Use |
|---------|-------------|-------------|
| **Function Chaining** | Sequential execution of activities | Step-by-step workflows |
| **Fan-out/Fan-in** | Parallel execution + aggregation | Batch processing |
| **SAGA** | Compensation for distributed transactions | Multi-service bookings |
| **Actor (Entity)** | Stateful object with serial operations | Inventory management |
| **Async HTTP** | Long-running operations (202 Accepted) | >5 second processes |

---

## ⚙️ Critical Configuration

### host.json (Durable Functions)
```json
{
  "extensions": {
    "durableTask": {
      "storageProvider": { "type": "azureStorage" },
      "tracing": { "traceInputsAndOutputs": true }
    }
  },
  "extensionBundle": {
    "id": "Microsoft.Azure.Functions.ExtensionBundle",
    "version": "[4.*, 5.0.0)"
  }
}
```

### Terraform - Flex Consumption (FC1)
```hcl
resource "azurerm_service_plan" "main" {
  sku_name = "FC1"  # CRITICAL: Always use FC1, never Y1
  
  function_app_config {
    deployment {
      storage_account_name = var.storage_account_name
    }
  }
}
```

---

## 📈 Performance & Scaling

| Metric | Target | Solution |
|--------|--------|----------|
| Throughput | 10,000 req/sec | Flex Consumption (0-1000 instances) |
| Entity Bottleneck | Serial processing | Partition by flight number |
| Storage Limits | 2,000 ops/sec | Upgrade to Durable Task Scheduler (DTS) |
| Cold Start | <2 seconds | Use Premium plan or keep warm |

---

## 🐛 Common Issues & Fixes

### Issue: Orchestration not starting
```bash
# Check storage connection
az storage account show-connection-string --name stlookingdev --query connectionString -o tsv

# Verify in Application Insights
az monitor app-insights query --app appi-travel-booking-dev --analytics-query "traces | where message contains 'Orchestration'"
```

### Issue: Terraform state locked
```bash
# Force unlock (use with caution)
terraform force-unlock <LOCK_ID>

# Prevent future locks: Enable blob versioning
az storage account blob-service-properties update --account-name tfstate123 --enable-versioning true
```

### Issue: Function deployment conflict
```bash
# Restart function app
az functionapp restart --name func-travel-booking-dev --resource-group rg-travel-booking-dev
```

---

## 🔐 Security Checklist

- [ ] Use Managed Identity for Azure resource access
- [ ] Store secrets in Azure Key Vault
- [ ] Enable HTTPS only (`azurerm_linux_function_app.https_only = true`)
- [ ] Set minimum TLS version 1.2
- [ ] Configure authentication (Azure AD, API keys)
- [ ] Enable Application Insights for audit logging
- [ ] Implement rate limiting (API Management)
- [ ] Use private endpoints for storage (production)

---

## 📦 Required NuGet Packages (.NET 10)

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.Azure.Functions.Worker" Version="2.0.0" />
  <PackageReference Include="Microsoft.Azure.Functions.Worker.Extensions.DurableTask" Version="2.0.0" />
  <PackageReference Include="Microsoft.Azure.Functions.Worker.Extensions.Http" Version="4.0.0" />
  <PackageReference Include="Microsoft.ApplicationInsights.WorkerService" Version="2.22.0" />
</ItemGroup>
```

---

## 🧪 Testing Strategy

### Unit Tests
- Mock `TaskOrchestrationContext` for orchestrators
- Test activity logic independently
- Verify compensation logic paths

### Integration Tests
```csharp
[Fact]
public async Task EndToEnd_SuccessfulBooking()
{
    // Start orchestration
    var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
        nameof(BookTripOrchestrator), request);
    
    // Wait for completion
    var result = await client.WaitForInstanceCompletionAsync(
        instanceId, timeout: TimeSpan.FromMinutes(2));
    
    Assert.Equal(OrchestrationRuntimeStatus.Completed, result.RuntimeStatus);
}
```

### Load Tests
- Use Azure Load Testing service
- Target: 1,000 concurrent orchestrations
- Monitor: Storage throttling, function instance count

---

## 📚 Project Files Summary

| File | Purpose |
|------|---------|
| `azure_durable.md` | Original requirements & code examples |
| `EXECUTION_PLAN.md` | Complete step-by-step implementation guide |
| `QUICK_REFERENCE.md` | This file - interview cheat sheet |
| `ARCHITECTURE.md` | Detailed system design document (create) |
| `DEPLOYMENT.md` | Production deployment checklist (create) |

---

## 🎬 Demo Script (5 minutes)

1. **Show Architecture (1 min)**: "This system handles flight and hotel bookings using the SAGA pattern..."
2. **Live Test (2 min)**: Execute booking via Postman, show Application Insights
3. **Trigger Failure (1 min)**: Book to "ErrorCity", demonstrate compensation
4. **Show Terraform (30 sec)**: Display modular infrastructure code
5. **CI/CD Pipeline (30 sec)**: GitHub Actions workflow overview

**Key Phrase**: "This project demonstrates enterprise patterns—distributed transactions, concurrency control, and infrastructure as code—deployed with automated CI/CD on Azure."

---

## 🔗 Essential Links

- [Your GitHub Repo](https://github.com/YOUR-USERNAME/durable-travel-booking) *(create after implementation)*
- [Azure Portal](https://portal.azure.com)
- [Durable Functions Docs](https://learn.microsoft.com/en-us/azure/azure-functions/durable/)
- [Terraform Azure Provider](https://registry.terraform.io/providers/hashicorp/azurerm/latest/docs)

---

## ⏱️ Implementation Timeline

| Week | Focus | Hours |
|------|-------|-------|
| 1 | Study & Setup | 15-20 |
| 2 | Code Implementation | 20-25 |
| 3 | Deployment & CI/CD | 15-20 |
| 4 | Documentation & Practice | 10-15 |
| **Total** | **3-4 weeks** | **60-80** |

---

**Last Updated:** February 14, 2026  
**Status:** ✅ Ready for Implementation  
**Next Step:** Install Terraform → `winget install Hashicorp.Terraform`
