# Basic DB Manager

A three-layered CRUD application built with C# and .NET 8, featuring a Windows Forms GUI, Web API, and Entity Framework Core.

## Architecture

### 1. Models Layer (ORM-based)
- **Product.cs**: Entity model with EF Core annotations
- **ApplicationDbContext.cs**: Database context with configuration and seed data

### 2. Web API Layer (Infrastructure)
- **DTOs/**: Data Transfer Objects for API communication
  - `ProductDto`, `CreateProductDto`, `UpdateProductDto`
- **Repositories/**: Repository pattern implementation
  - `IProductRepository`, `ProductRepository`
- **Services/**: Business logic layer
  - `IProductService`, `ProductService`
- **Controllers/**: API controllers
  - `ProductsController`
- **ApiStartup.cs**: API configuration and dependency injection

### 3. GUI Layer (Windows Forms)
- **MainForm.cs**: Windows Forms interface
- **Services/ApiClient.cs**: HTTP client for API communication

## Features

- **Create**: Add new products with validation
- **Read**: View all products in a data grid
- **Update**: Edit existing product details
- **Delete**: Remove products with confirmation
- **API Documentation**: Swagger UI available at `/swagger`

## Database

- **Provider**: SQL Server LocalDB
- **Connection String**: Configured in `appsettings.json`
- **Migration**: Database is created automatically on first run

## Running the Application

1. **Build the project**:
   ```bash
   dotnet build
   ```

2. **Run the application**:
   ```bash
   dotnet run
   ```

The application will:
1. Start the Web API server on `https://localhost:7001`
2. Launch the Windows Forms GUI
3. Create the database automatically if it doesn't exist

## API Endpoints

- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

## Layer Independence

- **GUI Layer**: Only communicates with API via HTTP client, no direct database access
- **API Layer**: Contains business logic, DTOs, and repository pattern implementation
- **Models Layer**: Pure entity definitions with EF Core configuration

## Technologies Used

- .NET 8.0
- Windows Forms
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server LocalDB
- Swagger/OpenAPI
- Newtonsoft.Json

## Project Structure

```
BasicDBManager/
├── Models/                 # ORM entities and DbContext
├── DTOs/                   # Data Transfer Objects
├── Repositories/           # Repository pattern implementation
├── Services/              # Business logic and API client
├── Controllers/           # Web API controllers
├── MainForm.cs            # Windows Forms GUI
├── Program.cs             # Application entry point
├── ApiStartup.cs          # API configuration
└── appsettings.json       # Configuration settings
```
