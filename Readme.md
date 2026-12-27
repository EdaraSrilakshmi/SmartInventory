# Smartproject – Order Management System

## Overview

Smartproject is a backend Order Management System developed using ASP.NET Core Web API, Entity Framework Core, SQL Server, LINQ, JWT Authentication, and Swagger/OpenAPI.

The system allows customers to register, login, browse products, add products to a cart, place orders, and view their own order history. Admin users can manage products.

## Technologies Used

* C#
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* LINQ
* JWT Authentication
* Swagger / OpenAPI
* BCrypt Password Hashing
* SQL Server LocalDB

## Features

### Authentication

* Customer registration
* Customer login
* JWT authentication
* Role-based authorization
* Admin and Customer roles
* Password hashing using BCrypt

### Product Management

* Create product
* View products
* View product by ID
* Update product
* Delete product
* Product search
* Pagination
* Stock validation

### Shopping Cart

* Add product to cart
* View logged-in customer's cart
* Remove product from cart
* Validate available stock
* Customer can access only their own cart

### Order Management

* Place order from cart
* Calculate total order amount
* Reduce product stock after order
* Clear cart after successful order
* View logged-in customer's order history
* View individual order
* Customer can access only their own orders

### Concurrency Handling

* SQL Server `RowVersion` is used for optimistic concurrency.
* Product stock is protected against conflicting simultaneous updates.
* `DbUpdateConcurrencyException` is handled and returns HTTP 409 Conflict.

### Error Handling and Validation

* Global exception handling middleware
* Required field validation
* Email validation
* Password minimum length validation
* Product price validation
* Product stock validation
* Cart quantity validation
* Insufficient stock validation

### Swagger

Swagger/OpenAPI is configured for testing all APIs.

JWT authentication can be tested using the Swagger **Authorize** button.

## Project Structure

```text
Smartproject
│
├── Controllers
│   ├── AuthController.cs
│   ├── ProductsController.cs
│   ├── CartController.cs
│   └── OrdersController.cs
│
├── Data
│   ├── ApplicationDbContext.cs
│   └── DbSeeder.cs
│
├── DTOs
│   ├── RegisterDto.cs
│   ├── LoginDto.cs
│   ├── ProductCreateDto.cs
│   └── ProductUpdateDto.cs
│
├── Middleware
│   └── ExceptionMiddleware.cs
│
├── Models
│   ├── User.cs
│   ├── Product.cs
│   ├── Cart.cs
│   ├── CartItem.cs
│   ├── Order.cs
│   └── OrderItem.cs
│
├── Migrations
│
├── Program.cs
└── appsettings.json
```

## Database

The application uses SQL Server LocalDB.

Default database:

```text
OrdderManagementSystem
```

Connection string format:

```text
Server=(localdb)\MSSQLLocalDB;
Database=OrdderManagementSystem;
Trusted_Connection=True;
TrustServerCertificate=True;
```

Entity Framework Core migrations are used for database schema management.

## How to Run the Project

### 1. Clone the Repository

```bash
git clone <your-github-repository-url>
```

### 2. Open the Project

Open the `.csproj` file in Visual Studio.

### 3. Restore Packages

```bash
dotnet restore
```

### 4. Build the Project

```bash
dotnet build
```

### 5. Run the Project

```bash
dotnet run
```

### 6. Open Swagger

After starting the application, open the Swagger URL shown in the Visual Studio terminal.

Example:

```text
https://localhost:7056/swagger
```

## API Flow

```text
Customer Registration
        ↓
Customer Login
        ↓
JWT Token
        ↓
Swagger Authorize
        ↓
Browse Products
        ↓
Add Product to Cart
        ↓
Place Order
        ↓
Stock Reduction
        ↓
Order History
```

## Authentication Flow

### Register

```http
POST /api/Auth/register
```

Example:

```json
{
  "name": "Ravi",
  "email": "ravi@example.com",
  "password": "Ravi@123"
}
```

### Login

```http
POST /api/Auth/login
```

Example:

```json
{
  "email": "ravi@example.com",
  "password": "Ravi@123"
}
```

The login API returns a JWT token.

Copy the token and use the Swagger **Authorize** button.

## Product APIs

```text
GET    /api/Products
GET    /api/Products/{id}
POST   /api/Products
PUT    /api/Products/{id}
DELETE /api/Products/{id}
```

Product listing supports:

```text
search
page
pageSize
```

Example:

```text
GET /api/Products?search=Laptop&page=1&pageSize=5
```

## Cart APIs

```text
GET    /api/Cart
POST   /api/Cart/add
DELETE /api/Cart/remove/{productId}
```

## Order APIs

```text
POST /api/Orders
GET  /api/Orders/my-orders
GET  /api/Orders/{id}
```

## Stock Management

Before placing an order, the system checks whether sufficient stock is available.

For example:

```text
Available Stock = 5
Requested Quantity = 3

Remaining Stock = 2
```

If requested quantity is greater than available stock, the order is rejected.

The system also uses SQL Server `RowVersion` for optimistic concurrency handling.

## Security

* JWT authentication is used for protected APIs.
* Admin-only APIs use role-based authorization.
* Passwords are stored as BCrypt hashes.
* Customers can access only their own cart and orders.
* JWT secrets should be stored securely using environment variables or User Secrets in production.

## Sample Roles

```text
Admin
Customer
```

Admin users can manage products.

Customers can browse products, manage their cart, place orders, and view their own orders.

## Error Handling

The application uses global exception middleware.

Unexpected server errors return:

```json
{
  "statusCode": 500,
  "message": "An unexpected error occurred."
}
```

Concurrency conflicts return HTTP `409 Conflict`.

Example:

```json
{
  "message": "Stock was changed by another order. Please try again."
}
```

## Author

Developed as an ASP.NET Core Web API project for learning and backend development practice.
