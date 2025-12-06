# URL Shortener Architecture

## Overview
This project is a simple URL shortener service. It allows users to convert long URLs into short, manageable links. When a user accesses a short link, they are redirected to the original URL.

## Technology Stack
- **Backend**: .NET 8 (ASP.NET Core Web API)
- **Database**: SQLite (using Entity Framework Core)
- **Frontend**: HTML5, CSS3, JavaScript (Vanilla) - Served as static files from the backend.

## Architecture Components

### 1. Data Layer (SQLite)
We will use a relational database to store the mappings. SQLite is chosen for simplicity and portability in this environment.

**Table: UrlMappings**
- `Id` (int, PK): Unique identifier.
- `OriginalUrl` (string): The original long URL.
- `ShortCode` (string, Unique, Index): The generated short code (e.g., "Ab12").
- `CreatedAt` (DateTime): Timestamp of creation.

### 2. Application Layer (.NET API)
The backend will expose RESTful endpoints and handle the business logic.

**Services:**
- `UrlShorteningService`: Handles the logic of converting an ID or random string into a unique ShortCode. We will use a Base62 encoding approach based on a random alphanumeric string or the database ID.

**API Endpoints:**
- `POST /api/shorten`:
    - Input: JSON `{ "url": "https://example.com" }`
    - Output: JSON `{ "shortCode": "Ab12", "shortUrl": "http://host/Ab12" }`
- `GET /{shortCode}`:
    - Behavior: Looks up the `ShortCode` in the database.
        - If found: Returns `302 Found` (or `301 Moved Permanently`) with `Location` header set to `OriginalUrl`.
        - If not found: Returns `404 Not Found`.

### 3. Presentation Layer (Frontend)
A single-page application (SPA) served from `wwwroot`.
- Input field for the long URL.
- "Shorten" button.
- Display area for the result.

## Scalability Considerations (Future Work)
- **Database**: Migrate to PostgreSQL or SQL Server for higher concurrency.
- **Caching**: Implement Redis to cache popular redirects and reduce database load.
- **Statelessness**: The API is stateless, allowing horizontal scaling behind a load balancer.
