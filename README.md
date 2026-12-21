# Investment Broker API | ASP.NET Core

RESTful API developed with **C# and ASP.NET Core**, simulating the core operations of an investment broker platform.

The project focuses on backend development, entity modeling, data persistence, authentication, authorization, and separation of responsibilities through a layered architecture.

## Technologies

- **C#**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **ASP.NET Core Identity**
- **JWT Bearer Authentication**
- **SQL Server** 

## Features

- User registration and authentication.
- Secure authentication using JWT Bearer tokens.
- Stock management and data retrieval.
- Comments associated with individual stocks.
- Portfolio management.
- User-stock relationships through an intermediate entity.
- Data persistence using Entity Framework Core.

## Architecture

The application follows a layered architecture, separating responsibilities across different components.

```text
Controllers
     |
     v
  Services
     |
     v
Repositories
     |
     v
    DAL
     |
     v
  Database
```

**Mappers** are used to transform objects between layers, facilitating communication and maintaining separation between application models and data transfer objects.

## Object Management

The application uses **DTOs (Data Transfer Objects)** to control the data exchanged between the API and its clients.

This approach avoids exposing persistence entities directly and allows each layer to work with the appropriate object representation.

## Design Patterns & Principles

- **Repository Pattern:** abstracts data access operations and separates persistence logic from business logic.
- **Dependency Injection:** promotes loose coupling and facilitates dependency management across application components.

## Authentication & Authorization

- **ASP.NET Core Identity:** handles user management and authentication-related operations.
- **JWT Bearer:** provides token-based authentication, allowing protected endpoints to validate incoming requests.

## Project Purpose

This project was developed as a practical exercise to strengthen backend development skills using the ASP.NET Core ecosystem, applying concepts of object-oriented programming, layered architecture, relational data modeling, and API security.

## API Endpoints

### Account

| Method | Endpoint | Description | Authentication |
|---|---------------|----------------------|--|
| POST | `/api/account/register` | Register a new user and generate a JWT - | Public |
| POST | `/api/account/login` | Authenticate a user and generate a JWT - | Public |

### Stock

| Method | Endpoint | Description | Authentication |
|---|---------------|--------------------------------|-------|
| GET | `/api/stock` | Retrieve all stocks with pagination | Public |
| GET | `/api/stock/{id}` | Retrieve a stock by ID | Public |
| POST | `/api/stock` | Create a new stock | JWT required |
| PUT | `/api/stock/{id}` | Update an existing stock | JWT required |
| DELETE | `/api/stock/{id}` | Delete a stock | JWT required |

### Comment

| Method | Endpoint | Description | Authentication |
|---|---------------|--------------------------------|-------|
| GET | `/api/comment` | Retrieve all comments | Public |
| GET | `/api/comment/{id}` | Retrieve a comment by ID | Public |
| POST | `/api/comment/{symbol}` | Create a comment for a stock | JWT required |
| PUT | `/api/comment/{id}` | Update an existing comment (owner only) | JWT required |
| DELETE | `/api/comment/{id}` | Delete an existing comment (owner only) | JWT required |

### Portfolio

| Method | Endpoint | Description | Authentication |
|---|---------------|--------------------------------|-------|
| GET    | `/api/portfolio` | Retrieve the authenticated user's portfolio | JWT required |
| POST   | `/api/portfolio?symbol={symbol}` | Add a stock to the authenticated user's portfolio | JWT required |
| DELETE | `/api/portfolio?symbol={symbol}` | Remove a stock from the authenticated user's portfolio | JWT required |

### Authentication

Protected endpoints require a valid JWT in the Authorization header:

```http
Authorization: Bearer YOUR_JWT_TOKEN
```
## API Usage Examples
### Account
REGISTER - api/account/register
![REGISTER](screenshots/register.png)

LOGIN - api/account/login
![LOGIN](screenshots/login.png)

### Stock
GET - api/stock
![GET STOCK](screenshots/stock_get.png)

### Portfolio
POST - api/portfolio?symbol=TSLA
![POST PORTFOLIO](screenshots/portfolio_post.png)
GET - api/portfolio
![GET PORTFOLIO](screenshots/portfolio_get.png)
