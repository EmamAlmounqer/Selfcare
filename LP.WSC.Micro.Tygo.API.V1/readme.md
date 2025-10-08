# Tygo API Documentation

## Overview
The Tygo API provides endpoints for managing phone numbers and retrieving plan information. This API supports number reservation, unreservation, extension of reservations, and plan retrieval functionality.

## Base URL
```
https://your-api-domain.com/Tygo
```

## Authentication
All endpoints require proper authentication headers. Include the `Device-id` header for device identification where applicable.

## API Endpoints

### 1. Get Available Numbers

Retrieves a list of available phone numbers with vanity level filtering and pagination.

**Endpoint:** `GET /Tygo/Numbers/AvailableNumbers`

**Query Parameters:**
- `pageNumber` (int, required): Page number for pagination
- `pageSize` (int, required): Number of items per page  
- `vanityLevelIDs` (string, required): Comma-separated list of vanity level IDs

**cURL Example:**
```bash
curl -X GET "https://your-api-domain.com/Tygo/Numbers/AvailableNumbers?pageNumber=1&pageSize=10&vanityLevelIDs=1,2,3" \
  -H "Content-Type: application/json"
```

**Success Response (200 OK):**
```json
{
  "AvailableNumbers": [
    {
      "MSISDN": "966501234567",
      "VanityLevel": 1
    },
    {
      "MSISDN": "966501234568", 
      "VanityLevel": 2
    }
  ],
  "Response": {
    "IsSuccess": true,
    "SuccessMessage": "",
    "Code": 8,
    "ErrorMessage": ""
  }
}
```

**Error Response (500 Internal Server Error):**
```json
{
  "ErrorCode": 500,
  "ErrorMessage": "Internal server error occurred"
}
```

### 2. Reserve Number

Reserves a specific phone number for a device.

**Endpoint:** `POST /Tygo/Numbers/ReserveNumber`

**Headers:**
- `Device-id` (string, optional): Device identifier

**Request Body:**
```
MSISDN=966501234567
```

**cURL Example:**
```bash
curl -X POST "https://your-api-domain.com/Tygo/Numbers/ReserveNumber" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -H "Device-id: device123" \
  -d "MSISDN=966501234567"
```

**Success Response (200 OK):**
```json
{
  "BookingCode": "BK123456789",
  "ReservationDate": "2024-01-15T10:30:00Z",
  "Response": {
    "IsSuccess": true,
    "SuccessMessage": "",
    "Code": 8,
    "ErrorMessage": ""
  }
}
```

**Error Response (401 Unauthorized):**
```json
{
  "ErrorCode": 401,
  "ErrorMessage": "Invalid MSISDN or reservation failed"
}
```

### 3. Unreserve Number

Removes the reservation for a specific phone number.

**Endpoint:** `POST /Tygo/Numbers/UnreserveNumber`

**Headers:**
- `Device-id` (string, optional): Device identifier

**Request Body:**
```
MSISDN=966501234567
```

**cURL Example:**
```bash
curl -X POST "https://your-api-domain.com/Tygo/Numbers/UnreserveNumber" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -H "Device-id: device123" \
  -d "MSISDN=966501234567"
```

**Success Response (200 OK):**
```json
{
  "Response": {
    "IsSuccess": true,
    "SuccessMessage": "",
    "Code": 8,
    "ErrorMessage": ""
  }
}
```

**Error Response (500 Internal Server Error):**
```json
{
  "ErrorCode": 500,
  "ErrorMessage": "Failed to unreserve number"
}
```

### 4. Extend Number Reservation

Extends the reservation period for a specific phone number.

**Endpoint:** `POST /Tygo/Numbers/ExtendNumberReservation`

**Headers:**
- `Device-id` (string, optional): Device identifier

**Request Body:**
```
MSISDN=966501234567
```

**cURL Example:**
```bash
curl -X POST "https://your-api-domain.com/Tygo/Numbers/ExtendNumberReservation" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -H "Device-id: device123" \
  -d "MSISDN=966501234567"
```

**Success Response (200 OK):**
```json
{
  "Response": {
    "IsSuccess": true,
    "SuccessMessage": "",
    "Code": 8,
    "ErrorMessage": ""
  }
}
```

**Error Response (500 Internal Server Error):**
```json
{
  "ErrorCode": 500,
  "ErrorMessage": "Failed to extend reservation"
}
```

### 5. Get Plans

Retrieves predefined plans/bundles for specific product codes.

**Endpoint:** `GET /Tygo/v1/Plans`

**Query Parameters:**
- `productCodes` (string, optional): Comma-separated list of product codes (default: "1")

**cURL Example:**
```bash
curl -X GET "https://your-api-domain.com/Tygo/v1/Plans?productCodes=1,2,3" \
  -H "Content-Type: application/json"
```

**Success Response (200 OK):**
```json
{
  "PreDefinedBundles": [
    {
      "PreDefinedBundle": [
        {
          "ID": 123,
          "Name": "Basic Plan",
          "IsPopular": false,
          "OriginalPrice": 100.00,
          "DiscountedPrice": 85.00,
          "DiscountPercentage": 15.0,
          "DiscountValue": 15.00,
          "VATPercentage": 15.0,
          "DiscountedPriceVATExc": 73.91,
          "OriginalPriceVATExc": 86.96,
          "DiscountedPriceVATIncl": 85.00,
          "OriginalPriceVATIncl": 100.00,
          "PaymentFrequency": "Monthly",
          "PlanCode": "BASIC001",
          "simType": "both",
          "MonthlyNetCost": 85.00,
          "MonthlyDiscountedPrice": 85.00,
          "MonthlyDiscountedPriceVATIncl": 85.00,
          "PlanCardPrice": 100.00,
          "PlanCardDiscountedPrice": 85.00,
          "Plan": [
            {
              "Name": "Data",
              "Type": "DATA",
              "Value": 1073741824,
              "Unit": "bytes",
              "PlanID": 456,
              "ChargingType": "PREPAID",
              "Validity": 30,
              "Countries": []
            }
          ],
          "Promotions": []
        }
      ],
      "ProductCode": 1
    }
  ],
  "Response": {
    "IsSuccess": true,
    "SuccessMessage": "",
    "Code": 8,
    "ErrorMessage": ""
  }
}
```

**Error Response (500 Internal Server Error):**
```json
{
  "ErrorCode": 500,
  "ErrorMessage": "Failed to retrieve plans"
}
```

## Response Codes

| Code | Description |
|------|-------------|
| 8 | Success |
| 401 | Unauthorized (FaultException) |
| 500 | Internal Server Error |

## Error Handling

All endpoints follow a consistent error handling pattern:

- **Success**: HTTP 200 with `Code: 8` in response
- **Validation Error**: HTTP 401 with error details
- **Server Error**: HTTP 500 with error details

## Data Models

### AvailableNumbersWithVanityLevel
```json
{
  "MSISDN": "string",
  "VanityLevel": "integer"
}
```

### ReserveNumberResponse
```json
{
  "BookingCode": "string",
  "ReservationDate": "string",
  "Response": {
    "IsSuccess": "boolean",
    "SuccessMessage": "string", 
    "Code": "integer",
    "ErrorMessage": "string"
  }
}
```

### TygoPreDefinedBundle
```json
{
  "ID": "integer",
  "Name": "string",
  "IsPopular": "boolean",
  "OriginalPrice": "decimal",
  "DiscountedPrice": "decimal",
  "DiscountPercentage": "decimal",
  "DiscountValue": "decimal",
  "VATPercentage": "decimal",
  "DiscountedPriceVATExc": "decimal",
  "OriginalPriceVATExc": "decimal",
  "DiscountedPriceVATIncl": "decimal",
  "OriginalPriceVATIncl": "decimal",
  "PaymentFrequency": "string",
  "PlanCode": "string",
  "simType": "string",
  "MonthlyNetCost": "decimal",
  "MonthlyDiscountedPrice": "decimal",
  "MonthlyDiscountedPriceVATIncl": "decimal",
  "PlanCardPrice": "decimal",
  "PlanCardDiscountedPrice": "decimal",
  "Plan": "array of TygoPreDefinedPlan",
  "Promotions": "array of TygoPackagePromotion"
}
```

### TygoPreDefinedPlan
```json
{
  "Name": "string",
  "Type": "string",
  "Value": "double",
  "Unit": "string",
  "PlanID": "integer",
  "ChargingType": "string",
  "Validity": "integer",
  "Countries": "array of strings"
}
```

### TygoPackagePromotion
```json
{
  "Type": "string",
  "Value": "string",
  "PromotionCode": "string",
  "IsMetrics": "boolean",
  "ExtendedValidity": "integer",
  "Validity": "integer"
}
```
