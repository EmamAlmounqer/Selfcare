# Tygo API Authentication

## Overview
The Tygo API uses a lightweight authentication system that validates `Sectokn` and `Loginid` headers without full session management overhead. This implementation maintains **100% compatibility** with the existing Selfcare authentication system while providing a streamlined experience for customer acquisition channels.

## Required Headers

### Mandatory Headers
```http
Sectokn: [Channel Security Token]
Loginid: [Encrypted Authentication Token]
```

### Optional Headers
```http
Userip: [Client IP Address]
Virgin-Device-Id: [Device Identifier]
```

## Decryption Process & Algorithm

### Token Format & Encryption
The `Loginid` header contains an encrypted token that follows the **exact same format** as the existing Selfcare system:

#### **Encrypted Token Structure:**
```
URL-Encoded(RijndaelEncrypt(TokenData, EncryptionKey))
```

#### **Token Data Format (Before Encryption):**
```
IpAddress|CreationTime|UserName|ChannelToken|ChannelID|ExpiryTime
```

**Example Raw Token Data:**
```
192.168.1.100|12/25/2023 14:30:00|12345|abc123token|1|12/25/2023 18:30:00
```

### Decryption Algorithm
The Tygo implementation uses **identical decryption logic** as ApiControllerMaster's CustomFilter:

```csharp
// Step 1: URL Decode the token
string decodedToken = HttpUtility.UrlDecode(loginidHeader);

// Step 2: Decrypt using Rijndael with fixed key
string decryptedData = RijndaelManagedEncryption.DecryptRijndael(
    decodedToken, 
    "1936-82548-ZR5H-62PR"  // Same hardcoded key as existing system
);

// Step 3: Parse pipe-separated values
string[] tokenParts = decryptedData.Split('|');
// tokenParts[0] = IpAddress
// tokenParts[1] = CreationTime  
// tokenParts[2] = UserName (RegId)
// tokenParts[3] = ChannelToken (must match Sectokn)
// tokenParts[4] = ChannelID
// tokenParts[5] = ExpiryTime
```

### Encryption Key
**Hardcoded Key (Same as Original System):**
```csharp
public static string Key = "1936-82548-ZR5H-62PR";
```

## Authentication Flow

1. **Header Validation**: Both `Sectokn` and `Loginid` headers must be present
2. **Token Decryption**: `Loginid` is decrypted using **identical RijndaelManagedEncryption** process
3. **Expiration Check**: Token must not be expired (same date format: "MM/dd/yyyy HH:mm:ss")
4. **Channel Validation**: `Sectokn` must match the `ChannelToken` in the decrypted token
5. **Success**: Authentication info stored for controller access

## Error Codes

| Code | Description |
|------|-------------|
| -401 | Sectokn header missing or empty |
| -402 | Loginid header missing or empty |
| -403 | Invalid Loginid token (decryption failed) |
| -404 | Invalid token expiration format |
| -405 | Authentication token has expired |
| -406 | Sectokn does not match authentication token |

## Usage Example

### API Request
```http
GET /Tygo/v1/Plans?productCodes=1,2,3 HTTP/1.1
Host: your-api-host
Sectokn: your-channel-token
Loginid: your-encrypted-login-token
Content-Type: application/json
```

### Success Response (HTTP 200)
```json
{
  "PreDefinedBundles": [...],
  "Response": {
    "Code": 8,
    "ErrorMessage": null
  }
}
```

### Error Response (HTTP 401)
```json
{
  "ErrorCode": -401,
  "ErrorMessage": "Sectokn header is required"
}
```

## Accessing Authentication Info in Controllers

```csharp
// Get authenticated user information
string regId = TygoAuthHelper.GetRegId();        // User ID from token
string channelId = TygoAuthHelper.GetChannelId(); // Channel ID from token
string ipAddress = TygoAuthHelper.GetIpAddress(); // IP from token
bool isAuth = TygoAuthHelper.IsAuthenticated();   // Check if authenticated

// Use regId for user-specific operations
if (!string.IsNullOrEmpty(regId))
{
    // User is authenticated - can access user-specific data
}
```

## Compatibility with Existing Selfcare System

### **100% Token Compatibility**
- **Same Encryption Algorithm**: Uses identical `RijndaelManagedEncryption`
- **Same Encryption Key**: `"1936-82548-ZR5H-62PR"` (hardcoded)
- **Same Token Format**: Pipe-separated values with same field order
- **Same Validation Logic**: Expiration check, channel token matching
- **Same Date Format**: `"MM/dd/yyyy HH:mm:ss"` for expiration parsing

### **Key Differences from ApiControllerMaster**
| Feature | ApiControllerMaster (CustomFilter) | Tygo Implementation |
|---------|-----------------------------------|-------------------|
| **Session Management** | Full session storage in database | ❌ No session management |
| **Database Writes** | Stores session data in WSCAPISession | ❌ No database writes |
| **Device Binding** | Validates device-session binding | ❌ Skipped for performance |
| **IP Validation** | Can validate IP address | ❌ Commented out (optional) |
| **Context Storage** | Uses ClientContext & HttpClientContext | ✅ Uses HttpContext.Items |
| **Authentication Logic** | ✅ Same decryption & validation | ✅ **Identical process** |

### **Shared Components**
Both implementations use the **exact same**:
- `VMKSAAuthentication.DecryptToken()` method
- `RijndaelManagedEncryption` class
- `ConfigurationsInfo.Key` encryption key
- Token validation rules and error handling

### **Migration Path**
Tokens generated by the existing Selfcare system can be used **directly** with the Tygo API without any modifications. This ensures seamless integration with existing authentication infrastructure.

## Benefits

✅ **Lightweight**: No session management overhead
✅ **Secure**: Validates encrypted tokens and expiration using proven algorithm
✅ **Compatible**: 100% token compatibility with existing Selfcare system
✅ **Simple**: Easy to use and understand
✅ **Flexible**: Can access user info when needed
✅ **Fast**: Minimal processing overhead
✅ **Proven**: Uses battle-tested encryption and validation logic
