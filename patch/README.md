# Tygo Integration v2.0 - Database Design & Implementation Guide

## Overview

This document provides comprehensive guidance for implementing Tygo order lifecycle management with a lean, efficient database design that leverages existing Selfcare tables as the source of truth while maintaining a minimal TygoOrders coordination table.

## Design Principles

### 1. **Lean TygoOrders Table**
- Acts as a **reference/coordinator** table, not source of truth
- Stores only Tygo-specific data that doesn't belong elsewhere
- Links to existing domain tables via foreign keys

### 2. **Existing Tables as Source of Truth**
- `Registration` - Customer information
- `Booked_Numbers` - Number reservation, customer details, and expiry information
- `ESimDetails` - eSIM activation data (extended with SMDP_URL only)
- `ServicePayment` - Payment transactions
- `PlanTransactionHistory` - Plan purchase history
- `OTP` - OTP management

### 3. **Minimal Schema Changes**
- Only add `SMDP_URL` to `ESimDetails` table
- Add `CustomerID` to `Registration` if missing
- No other table modifications required

### 4. **Removed Redundancies**
- **UserSelectedPlan table link removed** - Plan information stored in `TygoOrders.PlanID`
- **Expiry information** comes from `Booked_Numbers.BookingExpiryDate`
- **Eliminates unnecessary foreign key relationship**

## Database Schema

### TygoOrders Table (New - Lean Design)

```sql
CREATE TABLE [dbo].[TygoOrders] (
    -- Primary Key
    [ID] int IDENTITY(1,1) NOT NULL,
    
    -- Core Identifiers (Internal Generation)
    [VirginOrderId] nvarchar(100) NOT NULL,      -- ProviderOrderId
    [VirginCheckoutId] nvarchar(100) NOT NULL,   -- ProviderCheckoutId
    [TygoOrderId] nvarchar(100) NOT NULL,        -- Internal tracking
    [TygoCheckoutId] nvarchar(100) NULL,         -- From ConfirmOrderPayment
    [TygoTransactionId] nvarchar(100) NULL,      -- From ConfirmOrderPayment
    
    -- Foreign Keys (Links to Source of Truth)
    [RegID] int NOT NULL,                        -- FK to Registration
    [BookedNumberID] int NOT NULL,               -- FK to Booked_Numbers
    [ServicePaymentID] int NULL,                 -- FK to ServicePayment
    [ESimDetailsID] int NULL,                    -- FK to ESimDetails
    [OtpID] int NULL,                           -- FK to OTP
    
    -- Tygo-Specific Data Only
    [OrderStatus] int NOT NULL DEFAULT 1,        -- Order lifecycle status
    [PlanID] nvarchar(50) NOT NULL,             -- Plan identifier (no FK needed)
    [SimTypeId] int NOT NULL DEFAULT 1,          -- Always 1 for eSIM
    [ExpiresAt] datetime NOT NULL,               -- Order expiration
    [FeesJson] nvarchar(MAX) NULL,              -- JSON fees for bookkeeping
    [TotalAmount] decimal(18,2) NULL,            -- Total order amount
    [PaymentEntityType] nvarchar(50) NULL,       -- VISA, MASTERCARD, etc.
    [PaymentDate] datetime NULL,                 -- Payment confirmation date
    [NafathTransactionId] nvarchar(100) NULL,    -- Activation identifier
    [ActivationStatus] int NULL,                 -- Activation progress
    
    -- Audit Fields
    [CreatedAt] datetime NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime NOT NULL DEFAULT GETDATE(),
    [RowVersion] timestamp NOT NULL
);
```

### Schema Extensions

```sql
-- Add SMDP URL to ESimDetails (only missing field)
ALTER TABLE [dbo].[ESimDetails] ADD [SMDP_URL] nvarchar(500) NULL;

-- Add CustomerID to Registration if missing
ALTER TABLE [dbo].[Registration] ADD [CustomerID] nvarchar(100) NULL;
```

## API Endpoint Implementation

### 1. /PlaceOrder Flow

**Request Processing:**
```json
{
  "nationality": {"id": "1099988855", "idType": "1", "country_id": 113},
  "number": {"reservation_id": "1125874", "identifier": "96651221159"},
  "customer": {"email": "user@example.com", "name": "Ahmed", "contact_number": "966541114458"},
  "sim_type": 1,
  "plan_id": "41"
}
```

**Database Operations (Atomic Transaction):**

1. **Call CRM Service** - Get CustomerID and AccountNumber
2. **Create Registration Record** - Store customer info and CRM data
3. **Create Booked_Numbers Record** - Store nationality, number, customer details, and expiry
4. **Create ESimDetails Record** - Initialize eSIM record
5. **Generate OTP** - Create OTP record internally (no external service)
6. **Get Plan Pricing** - Fetch fees from external service
7. **Create TygoOrders Record** - Coordinate all relationships (no UserSelectedPlan needed)

**Implementation:**
```csharp
public async Task<PlaceOrderResponse> PlaceOrderAsync(PlaceOrderRequest request)
{
    using var transaction = await _context.Database.BeginTransactionAsync();
    
    try
    {
        // 1. Get CRM Customer Info
        var crmCustomer = await _crmService.GetOrCreateCustomerAsync(
            request.customer.email, request.nationality.id, request.nationality.idType);

        // 2. Create Registration
        var registration = new Registration
        {
            Email = request.customer.email,
            CustomerID = crmCustomer.CustomerId,
            AccountNumber = crmCustomer.AccountNumber,
            CreationDate = DateTime.Now,
            IsActive = true
        };
        _context.Registration.Add(registration);
        await _context.SaveChangesAsync();

        // 3. Create Booked_Numbers (includes expiry information)
        var bookedNumber = new Booked_Numbers
        {
            RegId = registration.ID,
            BookedNumber = request.number.identifier,
            Name = request.customer.name,
            Email = request.customer.email,
            CurrentMSISDN = request.customer.contact_number,
            IDNumber = request.nationality.id,
            IDType = int.Parse(request.nationality.idType),
            Nationality = request.nationality.country_id,
            NumberBookingCode = request.number.reservation_id,
            ReservationStatus = 1,
            ReservationTime = DateTime.Now,
            BookingExpiryDate = DateTime.Now.AddHours(24), // Expiry stored here
            PaymentStatus = 0
        };
        _context.Booked_Numbers.Add(bookedNumber);
        await _context.SaveChangesAsync();

        // 4. Create ESimDetails
        var esimDetails = new ESimDetails
        {
            RegID = registration.ID,
            BookedNumberID = bookedNumber.ID,
            IsESIM = true,
            IsValid = true
        };
        _context.ESimDetails.Add(esimDetails);
        await _context.SaveChangesAsync();

        // 5. Generate OTP (Internal Generation)
        var otp = new OTP
        {
            Code = GenerateOTPCode(), // Generate 6-digit OTP
            MSISDN = request.customer.contact_number,
            Email = request.customer.email,
            CreationDate = DateTime.Now,
            ExpiryDate = DateTime.Now.AddMinutes(5), // 5 minute expiry
            IsUsed = false
        };
        _context.OTP.Add(otp);
        await _context.SaveChangesAsync();

        // 6. Get Plan Pricing
        var planPricing = await _planPricingService.GetPlanPricingAsync(request.plan_id);

        // 7. Create TygoOrders (Coordinator - No UserSelectedPlan needed)
        var tygoOrder = new TygoOrders
        {
            VirginOrderId = GenerateVirginOrderId(),
            VirginCheckoutId = GenerateVirginCheckoutId(),
            TygoOrderId = GenerateTygoOrderId(),
            RegID = registration.ID,
            BookedNumberID = bookedNumber.ID,
            ESimDetailsID = esimDetails.ID,
            OtpID = otp.Id,
            // UserSelectedPlanID removed - redundant
            OrderStatus = 1, // Pending
            PlanID = request.plan_id, // Plan ID stored directly
            SimTypeId = request.sim_type,
            ExpiresAt = bookedNumber.BookingExpiryDate.Value, // Use expiry from Booked_Numbers
            FeesJson = JsonSerializer.Serialize(planPricing.Fees),
            TotalAmount = planPricing.TotalAmount
        };
        _context.TygoOrders.Add(tygoOrder);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return new PlaceOrderResponse
        {
            IsSucceeded = true,
            ReturnData = new PlaceOrderData
            {
                VirginOrderId = tygoOrder.VirginOrderId,
                VirginCheckoutId = tygoOrder.VirginCheckoutId,
                CurrentState = "PENDING",
                SimTypeId = tygoOrder.SimTypeId,
                ExpiresAt = tygoOrder.ExpiresAt,
                Fees = planPricing.Fees,
                Otp = new OtpData
                {
                    Id = otp.Id.ToString(),
                    OtpFor = otp.MSISDN
                }
            }
        };
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        throw;
    }
}

// Helper method for OTP generation
private string GenerateOTPCode()
{
    return Random.Shared.Next(100000, 999999).ToString(); // 6-digit OTP
}
```

### 2. /VerifyOrderOtp Flow

**Database Operations:**
- Query TygoOrders to get OTP reference
- Verify OTP using existing OTP table
- Update order status if verification succeeds

### 3. /ResendOrderOtp Flow

**Database Operations:**
- Generate new OTP record internally (no external service)
- Update TygoOrders.OtpID to reference new OTP
- Return new OTP details

**Implementation:**
```csharp
public async Task<ResendOTPResponse> ResendOrderOtpAsync(string virginOrderId)
{
    var tygoOrder = await _context.TygoOrders
        .Include(t => t.BookedNumber)
        .FirstOrDefaultAsync(t => t.VirginOrderId == virginOrderId);

    if (tygoOrder == null)
        return new ResendOTPResponse { IsSucceeded = false, ErrorMessage = "Order not found" };

    // Generate new OTP internally
    var newOtp = new OTP
    {
        Code = GenerateOTPCode(), // Generate 6-digit OTP
        MSISDN = tygoOrder.BookedNumber.CurrentMSISDN,
        Email = tygoOrder.BookedNumber.Email,
        CreationDate = DateTime.Now,
        ExpiryDate = DateTime.Now.AddMinutes(5), // 5 minute expiry
        IsUsed = false
    };
    _context.OTP.Add(newOtp);
    await _context.SaveChangesAsync();

    // Update TygoOrders to reference new OTP
    tygoOrder.OtpID = newOtp.Id;
    tygoOrder.UpdatedAt = DateTime.Now;
    await _context.SaveChangesAsync();

    return new ResendOTPResponse
    {
        IsSucceeded = true,
        ReturnData = new OtpData
        {
            Id = newOtp.Id.ToString(),
            OtpFor = newOtp.MSISDN
        }
    };
}
```

### 4. /ConfirmOrderPayment Flow

**Request Processing:**
```json
{
  "VirginOrderId": "VO-20241028-ABC12345",
  "amount": 250,
  "VirginCheckoutId": "VC-DEF67890",
  "tygoCheckoutId": "t25414585",
  "tygoTransactionId": "14585554585445145",
  "paymentStatus": true,
  "date": "2023-06-01T10:32:06.241Z",
  "tygoOrderId": "TO-20241028-GHI98765",
  "entityType": "VISA"
}
```

**Database Operations:**
1. **Create ServicePayment Record** - Store payment transaction
2. **Create PlanTransactionHistory Record** - Link to ServicePayment
3. **Update TygoOrders** - Add payment references and update status

### 5. /CancelOrder Flow

**Request Processing:**
```json
{
  "ProviderOrderId": "VO-20241028-ABC12345",
  "reservedNumber": "0578741111",
  "idCardNumber": "10922222222",
  "cardType": "NationalId",
  "ContractType": 1
}
```

**Database Operations & Rollbacks:**
1. **Call Number Unreservation Service** - Release reserved number
2. **Update TygoOrders.OrderStatus** - Set to 4 (Cancelled)
3. **Update Booked_Numbers.ReservationStatus** - Set to 3 (Cancelled)
4. **Update Booked_Numbers.PaymentStatus** - Set to 3 (Cancelled)
5. **Invalidate ESimDetails** - Set IsValid = false if exists

**External Service Calls:**
- Number Reservation Service (unreserve number)

### 6. /CheckoutActivation Flow

**Database Operations:**
1. **Call External CAS Service** - Activate eSIM
2. **Update ESimDetails** - Store SMDP_URL, IMSI, ICCID from activation response
3. **Update TygoOrders** - Set activation status and Nafath transaction ID

**External Service Response:**
```json
{
  "isSuccess": true,
  "msisdn": "96651221159",
  "responseCode": "200",
  "responseMessage": "Activation successful",
  "esimData": {
    "imsi": "123456789012345",
    "smdpurl": "SMDP420051007391856"
  }
}
```

### 7. /GetOrderById Flow

**Database Query (Single Query - No UserSelectedPlan join needed):**
```csharp
public async Task<GetOrderResponse> GetOrderByIdAsync(string orderId)
{
    var orderData = await _context.TygoOrders
        .Where(t => t.VirginOrderId == orderId)
        .Select(t => new GetOrderData
        {
            OrderId = t.VirginOrderId,
            CheckoutId = t.VirginCheckoutId,
            OrderStatus = GetOrderStatusText(t.OrderStatus),
            SimType = t.SimTypeId.ToString(),
            Number = new NumberData
            {
                Number = t.BookedNumber.BookedNumber,
                Vanity = new VanityData { Id = 0 },
                ExpiresAt = t.BookedNumber.BookingExpiryDate ?? DateTime.MinValue // Expiry from Booked_Numbers
            },
            Esim = new EsimData
            {
                Smdp = t.ESimDetails.SMDP_URL ?? string.Empty
            }
        })
        .FirstOrDefaultAsync();

    return new GetOrderResponse
    {
        IsSucceeded = orderData != null,
        ReturnData = orderData
    };
}
```

## Entity Framework Implementation

### Repository Pattern

The implementation uses the Repository pattern with compiled queries for optimal performance:

```csharp
public interface ITygoOrderRepository
{
    Task<TygoOrderStatusDto> GetOrderStatusAsync(string virginOrderId);
    Task<int> UpdateOrderStatusAsync(string virginOrderId, int newStatus);
    Task<TygoOrderCompleteDto> GetCompleteOrderAsync(string virginOrderId);
    Task<TygoOrderOtpDto> GetOrderOtpAsync(string virginOrderId);
    // ... other methods
}
```

### Compiled Queries for Performance

```csharp
// Example compiled query - No UserSelectedPlan join needed
private static readonly Func<WSCEntities, string, Task<TygoOrderCompleteDto>> GetCompleteOrderQuery =
    EF.CompileAsyncQuery((WSCEntities ctx, string virginOrderId) =>
        (from t in ctx.TygoOrders
         join r in ctx.Registration on t.RegID equals r.ID
         join bn in ctx.Booked_Numbers on t.BookedNumberID equals bn.ID
         join es in ctx.ESimDetails on t.ESimDetailsID equals es.ID into esGroup
         from es in esGroup.DefaultIfEmpty()
         where t.VirginOrderId == virginOrderId
         select new TygoOrderCompleteDto
         {
             VirginOrderId = t.VirginOrderId,
             CustomerEmail = r.Email,
             MSISDN = bn.BookedNumber,
             NumberExpiresAt = bn.BookingExpiryDate ?? DateTime.MinValue, // Expiry from Booked_Numbers
             PlanID = t.PlanID, // Plan ID directly from TygoOrders
             SMDP_URL = es.SMDP_URL
             // ... other fields
         }).FirstOrDefault());
```

## Helper Classes & Status Management

### Order Status Helper

```csharp
public static class TygoOrderStatusHelper
{
    public const int PENDING = 1;
    public const int OTP_VERIFIED = 2;
    public const int PAYMENT_CONFIRMED = 3;
    public const int ACTIVATED = 4;
    public const int CANCELLED = 5;
    public const int FAILED = 6;

    public static string GetStatusText(int status) => status switch
    {
        PENDING => "PENDING",
        OTP_VERIFIED => "OTP_VERIFIED",
        PAYMENT_CONFIRMED => "PAYMENT_CONFIRMED",
        ACTIVATED => "ACTIVATED",
        CANCELLED => "CANCELLED",
        FAILED => "FAILED",
        _ => "UNKNOWN"
    };
}
```

### Identifier Generation

```csharp
public static class TygoIdentifierGenerator
{
    public static string GenerateVirginOrderId()
        => $"VO-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    
    public static string GenerateVirginCheckoutId()
        => $"VC-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
}
```

## External Service Integration

### Required External Services

1. **CRM Service** - Customer management
2. **Activation Service (CAS)** - eSIM activation
3. **Plan Pricing Service** - Plan fees and pricing
4. **Number Reservation Service** - Number management
5. **SMS Service** - Notifications (optional)

**Note:** OTP generation and verification is handled internally using the existing OTP table, no external OTP service required.

### Service Interface Examples

```csharp
public interface ICRMService
{
    Task<CRMCustomerInfo> GetOrCreateCustomerAsync(string email, string nationalId, string idType);
}

public interface IActivationService
{
    Task<ActivationResult> ActivateAsync(ActivationRequest request);
    Task<string> GetSMDPByMSISDNAsync(string msisdn);
}

// OTP operations are handled internally - no external service interface needed
public static class InternalOTPHelper
{
    public static string GenerateOTPCode() => Random.Shared.Next(100000, 999999).ToString();
    
    public static bool IsOTPExpired(DateTime expiryDate) => DateTime.Now > expiryDate;
    
    public static bool ValidateOTPCode(string inputCode, string storedCode) => inputCode == storedCode;
}
```

## Data Flow Mapping

### Field Mapping Reference

| Tygo Field | Database Location | Table.Column |
|------------|------------------|--------------|
| nationality.id | Booked_Numbers.IDNumber | IDNumber |
| nationality.idType | Booked_Numbers.IDType | IDType |
| nationality.country_id | Booked_Numbers.Nationality | Nationality |
| number.identifier | Booked_Numbers.BookedNumber | BookedNumber |
| number.reservation_id | Booked_Numbers.NumberBookingCode | NumberBookingCode |
| customer.email | Registration.Email / Booked_Numbers.Email | Email |
| customer.name | Booked_Numbers.Name | Name |
| customer.contact_number | Booked_Numbers.CurrentMSISDN | CurrentMSISDN |
| plan_id | TygoOrders.PlanID | PlanID |
| sim_type | TygoOrders.SimTypeId | SimTypeId |
| ProviderOrderId | TygoOrders.VirginOrderId | VirginOrderId |
| ProviderCheckoutId | TygoOrders.VirginCheckoutId | VirginCheckoutId |
| SMDP URL | ESimDetails.SMDP_URL | SMDP_URL |
| **Expiry Information** | **Booked_Numbers.BookingExpiryDate** | **BookingExpiryDate** |

## Rollback Procedures

### Order Cancellation Rollbacks

When cancelling an order, the following rollbacks must be performed:

1. **Number Reservation** - Call external service to unreserve number
2. **Order Status** - Update TygoOrders.OrderStatus = 4 (Cancelled)
3. **Number Status** - Update Booked_Numbers.ReservationStatus = 3 (Cancelled)
4. **Payment Status** - Update Booked_Numbers.PaymentStatus = 3 (Cancelled)
5. **eSIM Validity** - Set ESimDetails.IsValid = false (if activated)
6. **CAS Deactivation** - Call external service if eSIM was activated

### Transaction Failure Rollbacks

All API endpoints use database transactions to ensure atomicity. If any step fails:

1. **Database Transaction Rollback** - All database changes are reverted
2. **External Service Compensation** - Call compensating operations if needed
3. **Logging** - Log error details for troubleshooting
4. **Error Response** - Return appropriate error message to caller

## Performance Considerations

### Database Optimization

1. **Compiled Queries** - Use EF compiled queries for frequently executed operations
2. **Selective Loading** - Only load required fields in queries
3. **Batch Operations** - Use ExecuteUpdateAsync for bulk updates
4. **Connection Pooling** - Leverage EF connection pooling
5. **Reduced Joins** - Eliminated UserSelectedPlan join improves query performance

### Caching Strategy

1. **Plan Data** - Cache plan information and pricing
2. **Customer Data** - Cache frequently accessed customer information
3. **Status Lookups** - Use in-memory status helpers instead of database lookups

## Benefits of Removing UserSelectedPlan Link

### 1. **Simplified Schema**
- **Fewer foreign keys** - Reduced complexity
- **Fewer joins** - Better query performance
- **Cleaner relationships** - More maintainable code

### 2. **Performance Improvements**
- **Faster queries** - One less table join
- **Reduced memory usage** - Smaller result sets
- **Better indexing** - Simpler index strategies

### 3. **Data Consistency**
- **Single source of truth** - Plan ID stored in TygoOrders.PlanID
- **Expiry from Booked_Numbers** - Natural location for reservation expiry
- **No data duplication** - Eliminates redundant plan references

### 4. **Maintenance Benefits**
- **Fewer dependencies** - Easier to modify schema
- **Simpler migrations** - Less complex database updates
- **Reduced testing** - Fewer relationships to validate

## Deployment Instructions

### 1. Database Schema Deployment

```bash
# Run the updated patch script
sqlcmd -S [ServerName] -d [DatabaseName] -i "tygo_db_patch_v2.sql"
```

### 2. Application Deployment

1. **Copy Helper Classes** - Add .cs files to your project
2. **Register Services** - Configure dependency injection (no UserSelectedPlan service needed)
3. **Update Configuration** - Add external service endpoints
4. **Test Integration** - Verify all endpoints work correctly

### 3. Dependency Injection Setup

```csharp
// In Startup.cs or Program.cs - Simplified without UserSelectedPlan services
services.AddScoped<ITygoOrderRepository, TygoOrderRepository>();
services.AddScoped<TygoOrderService>();
services.AddScoped<ICRMService, CRMService>();
services.AddScoped<IActivationService, ActivationService>();
services.AddScoped<IPlanPricingService, PlanPricingService>();
services.AddScoped<INumberReservationService, NumberReservationService>();
// No UserSelectedPlan service registration needed
```

## Monitoring & Analytics

### Key Metrics to Track

1. **Order Volume** - Orders per day/hour
2. **Conversion Rates** - Order completion rates by status
3. **Performance Metrics** - API response times (improved with fewer joins)
4. **Error Rates** - Failed transactions and reasons
5. **External Service Health** - Response times and availability

### Reporting Queries (Simplified)

```csharp
// Daily order statistics - No UserSelectedPlan join needed
public async Task<List<OrderStatisticsDto>> GetOrderStatisticsAsync(DateTime fromDate, DateTime toDate)
{
    return await _context.TygoOrders
        .Where(t => t.CreatedAt >= fromDate && t.CreatedAt <= toDate)
        .GroupBy(t => t.CreatedAt.Date)
        .Select(g => new OrderStatisticsDto
        {
            Date = g.Key,
            TotalOrders = g.Count(),
            PendingOrders = g.Count(t => t.OrderStatus == 1),
            ActivatedOrders = g.Count(t => t.OrderStatus == 4),
            TotalRevenue = g.Where(t => t.OrderStatus == 3 || t.OrderStatus == 4)
                           .Sum(t => t.TotalAmount ?? 0)
        })
        .OrderBy(s => s.Date)
        .ToListAsync();
}
```

---

## Conclusion

This updated implementation provides an even leaner, more efficient approach to Tygo integration that:

- **Eliminates redundant relationships** - Removed UserSelectedPlan link
- **Simplifies data flow** - Expiry information from natural source (Booked_Numbers)
- **Improves performance** - Fewer table joins and simpler queries
- **Reduces complexity** - Cleaner schema with fewer dependencies
- **Maintains all functionality** - No loss of features or capabilities
- **Easier maintenance** - Simpler relationships and fewer moving parts

The design continues to follow SOLID principles and clean architecture patterns while being even more streamlined and efficient for the Tygo integration requirements.
