# RateLimitMiddleware

Custom rate limiting middleware implementation for ASP.NET Core applications, providing flexible request throttling to protect APIs from abuse.

## Overview

* Custom middleware implementation for rate limiting in ASP.NET Core
* Supports multiple rate limiting strategies (Fixed Window, Sliding Window, Token Bucket, Concurrency)
* IP-based and endpoint-specific throttling
* Configurable via appsettings.json

This documentation describes how to configure and use the rate limiting middleware in your ASP.NET Core projects.

## Repository structure (summary)

* RateLimit.API.sln
* Middlewares/ (custom middleware implementations)
* RateLimiting/ (rate limiter core logic and interfaces)
* Properties/ (project configuration)
* Program.cs (application entry point)
* appsettings.json (configuration file)
* RateLimit.API.http (test requests)

## Requirements

* .NET 6.0 SDK or later (use `dotnet --version`)
* Basic understanding of ASP.NET Core middleware pipeline

## Configuration

Configure rate limiting in `appsettings.json`:

```json
{
  "RateLimiting": {
    "EnableRateLimiting": true,
    "PermitLimit": 100,
    "Window": "00:01:00",
    "QueueLimit": 0,
    "QueueProcessingOrder": "OldestFirst"
  }
}
```

Configuration options:

* `EnableRateLimiting`: Enable/disable rate limiting globally
* `PermitLimit`: Maximum number of requests allowed in the time window
* `Window`: Time window for rate limiting (format: HH:MM:SS)
* `QueueLimit`: Number of requests to queue when limit is exceeded
* `QueueProcessingOrder`: Order to process queued requests (OldestFirst or NewestFirst)

## Running the application (Windows / PowerShell)

1. Open a PowerShell terminal in the repository root.
2. Restore and build:

```
dotnet restore
dotnet build
```

3. Run the API:

```
dotnet run
```

By default the API exposes endpoints with rate limiting middleware applied.

## Main rate limiting strategies

* Fixed Window

  + Limits requests in fixed time windows
  + Simple implementation but can allow burst traffic at window boundaries
  + Use case: General API protection
* Sliding Window

  + Smoother than fixed window, prevents burst traffic at boundaries
  + Use case: Better traffic smoothing, more accurate rate limiting
* Token Bucket

  + Allows burst traffic while maintaining average rate
  + Use case: APIs that need to handle occasional bursts
* Concurrency Limiter

  + Limits simultaneous requests rather than rate
  + Use case: Resource-intensive operations (file uploads, heavy computations)

## Response headers

When rate limiting is active, responses include:

* `X-RateLimit-Limit`: Maximum number of requests allowed in the window
* `X-RateLimit-Remaining`: Number of requests remaining in current window
* `X-RateLimit-Reset`: Unix timestamp when the rate limit resets
* `Retry-After`: Seconds until client can retry (included in 429 responses)

## Testing the rate limiter

Use the included `RateLimit.API.http` file for testing rate limits.

Using PowerShell to test rate limiting:

```powershell
1..15 | ForEach-Object {
    Invoke-RestMethod -Uri "http://localhost:5000/api/endpoint"
    Start-Sleep -Milliseconds 100
}
```

## Important technical notes

* The middleware uses in-memory storage by default (can be extended to use Redis/SQL)
* Client identification is based on IP address by default
* Different rate limiting policies can be applied to different endpoints
* The middleware integrates with ASP.NET Core's built-in rate limiting infrastructure
