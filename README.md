# XMLA Server

A C# implementation of an XMLA (XML for Analysis) server that provides SOAP-based access to analytical data sources using the Microsoft XMLA protocol.

## Features

- **XMLA Protocol Support**: Full implementation of XMLA SOAP endpoints
- **Discover Operations**: Support for all standard XMLA discovery methods
- **Execute Operations**: MDX query execution and statement processing
- **DAX Query Support**: Execute DAX queries with sample data model
- **ANTLR DAX Parser**: Complete parser with AST generation for DAX queries
- **Data Source Management**: Configurable data source connections
- **Security**: Authentication, HTTPS enforcement, and CORS support
- **Performance**: Configurable caching and request limits
- **REST API**: Modern REST endpoints for DAX queries
- **Extensible**: Modular architecture for adding custom data sources

## Quick Start

### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code (optional)

### Running the Server

1. Clone or download the project
2. Navigate to the project directory
3. Run the server:

```bash
dotnet run
```

The server will start on `https://localhost:5001` and `http://localhost:5000`.

### Testing the XMLA Endpoint

The XMLA endpoint is available at `/xmla`. You can test it by sending SOAP requests:

#### DAX Query Example

```xml
POST /xmla
Content-Type: text/xml; charset=utf-8

<?xml version="1.0" encoding="utf-8"?>
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
  <soap:Body>
    <Execute xmlns="urn:schemas-microsoft-com:xml-analysis">
      <Command>
        <Statement>EVALUATE Sales</Statement>
      </Command>
      <Properties>
        <PropertyList>
          <DataSourceInfo>Provider=XMLA;Data Source=LocalServer</DataSourceInfo>
          <Catalog>SampleCatalog</Catalog>
          <Format>Tabular</Format>
        </PropertyList>
      </Properties>
    </Execute>
  </soap:Body>
</soap:Envelope>
```

### Testing DAX Queries via REST API

The server provides modern REST endpoints for DAX queries:

```http
POST /api/dax/execute
Content-Type: application/json

{
  "query": "EVALUATE Sales",
  "catalog": "SampleCatalog",
  "dataSource": "LocalServer"
}
```

### Running Tests

Use the provided test scripts to verify DAX functionality:

```bash
# For Bash/Linux/macOS
./test-dax.sh

# For PowerShell/Windows
./test-dax.ps1
```

## Configuration

Configure the server through `appsettings.json`:

```json
{
  "XmlaServer": {
    "DataSources": [
      {
        "Name": "LocalServer",
        "Description": "XMLA Server Local Data Source",
        "ConnectionString": "Provider=XMLA;Data Source=LocalServer",
        "Type": "Sample"
      }
    ],
    "Security": {
      "EnableAuthentication": false,
      "AllowedOrigins": ["*"],
      "RequireHttps": false
    },
    "Performance": {
      "MaxConcurrentRequests": 100,
      "RequestTimeoutSeconds": 300,
      "EnableCaching": true,
      "CacheExpirationMinutes": 30
    }
  }
}
```

### Configuration Options

#### Data Sources
- `Name`: Unique identifier for the data source
- `Description`: Human-readable description
- `ConnectionString`: Connection string for the data source
- `Type`: Data source type (currently supports "Sample")

#### Security
- `EnableAuthentication`: Enable/disable basic authentication
- `AllowedOrigins`: CORS allowed origins (use ["*"] for all)
- `RequireHttps`: Enforce HTTPS connections

#### Performance
- `MaxConcurrentRequests`: Maximum concurrent request limit
- `RequestTimeoutSeconds`: Request timeout in seconds
- `EnableCaching`: Enable response caching
- `CacheExpirationMinutes`: Cache expiration time

## DAX Parser

The server includes a complete ANTLR4-based DAX parser that can:
- Parse DAX queries into Abstract Syntax Trees (AST)
- Extract table and column references for optimization
- Provide detailed syntax error reporting
- Support complex DAX constructs like EVALUATE, SUMMARIZE, CALCULATETABLE
- Generate metadata for query execution planning

See [DAX_PARSER_README.md](DAX_PARSER_README.md) for detailed documentation.

## Supported XMLA Operations

### Discover Methods
- `DISCOVER_DATASOURCES`: List available data sources
- `DBSCHEMA_CATALOGS`: List available catalogs
- `MDSCHEMA_CUBES`: List available cubes
- `MDSCHEMA_DIMENSIONS`: List cube dimensions
- `MDSCHEMA_HIERARCHIES`: List dimension hierarchies
- `MDSCHEMA_MEASURES`: List available measures
- `MDSCHEMA_MEMBERS`: List hierarchy members
- `MDSCHEMA_PROPERTIES`: List member properties
- `DISCOVER_SCHEMA_ROWSETS`: List available schema rowsets

### Execute Methods
- **MDX Queries**: Execute MDX (Multidimensional Expressions) queries
- **Statements**: Execute other XMLA statements

## Architecture

The server follows a modular architecture:

- **Controllers**: Handle HTTP endpoints
- **Middleware**: Process SOAP requests and security
- **Services**: Implement XMLA business logic
- **Models**: Define request/response structures
- **Configuration**: Manage server settings

### Key Components

- `XmlaSoapMiddleware`: Handles SOAP request/response processing
- `SecurityMiddleware`: Implements authentication and security policies
- `XmlaService`: Main service orchestrating XMLA operations
- `DiscoverService`: Implements XMLA Discover operations
- `ExecuteService`: Implements XMLA Execute operations
- `DataSourceService`: Manages data source connections

## Development

### Project Structure
```
XmlaServer/
├── Controllers/          # HTTP controllers
├── Middleware/          # Custom middleware
├── Models/              # Data models and DTOs
├── Services/            # Business logic services
├── Program.cs           # Application entry point
├── appsettings.json     # Configuration
└── XmlaServer.csproj    # Project file
```

### Building
```bash
dotnet build
```

### Testing
```bash
dotnet test
```

### Adding Custom Data Sources

To add support for new data source types:

1. Extend the `DataSourceService` class
2. Implement connection logic for your data source type
3. Add appropriate configuration in `appsettings.json`
4. Update the `ExecuteService` to handle queries for your data source

## License

MIT License - see LICENSE file for details.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## Support

For issues and questions, please create an issue in the project repository.