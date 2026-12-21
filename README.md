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
<img width="1437" height="942" alt="image" src="https://github.com/user-attachments/assets/342bf29b-78d9-45a8-aa6d-5e635c0dbf34" />
LOGIN - api/account/login
<img width="1437" height="1036" alt="image" src="https://github.com/user-attachments/assets/1c2ae1e2-061c-41fb-8227-5964da06287c" />

### Stock
GET - api/stock
<img width="1417" height="993" alt="image" src="https://github.com/user-attachments/assets/1426e6e8-9b6e-443d-801a-72b6b341fa69" />
<img width="1426" height="388" alt="image" src="https://github.com/user-attachments/assets/475ab7e1-bddd-4bf9-b06d-66c2aba4e123" />

### Portfolio
POST - api/portfolio?symbol=TSLA
<img width="1430" height="956" alt="image" src="https://github.com/user-attachments/assets/3f07ea68-95dd-498c-8627-17fcb4df14c2" />
<img width="1427" height="976" alt="image" src="https://github.com/user-attachments/assets/d61bf808-62cb-4a18-85e6-c2feb304d31e" />
GET - api/portfolio
<img width="1420" height="396" alt="image" src="https://github.com/user-attachments/assets/deed32a8-e7ec-4f03-875d-ddacf4ee2091" />
