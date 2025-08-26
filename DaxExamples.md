# DAX Query Examples

This document demonstrates the DAX query functionality implemented in the XMLA Server.

## Sample Data Model

The server includes a sample data model with three tables:

### Sales Table
- SalesAmount (Currency)
- Quantity (Integer)
- ProductKey (Integer)
- DateKey (DateTime)
- CustomerKey (Integer)

### Products Table
- ProductKey (Integer)
- ProductName (String)
- Category (String)
- UnitPrice (Currency)

### Customers Table
- CustomerKey (Integer)
- CustomerName (String)
- City (String)
- Country (String)

## DAX Query Examples

### 1. Basic EVALUATE Query
```dax
EVALUATE Sales
```
Returns all rows from the Sales table.

### 2. EVALUATE with Products
```dax
EVALUATE Products
```
Returns all products with their details.

### 3. SUMMARIZE Query
```dax
SUMMARIZE(Sales, Sales[ProductKey], "Total", SUM(Sales[Amount]))
```
Groups sales by ProductKey and calculates total sales amount.

### 4. CALCULATETABLE with Filter
```dax
CALCULATETABLE(Sales, Sales[SalesAmount] > 100)
```
Returns only sales records where SalesAmount is greater than 100.

### 5. VAR and RETURN Example
```dax
VAR TotalSales = SUM(Sales[SalesAmount])
RETURN Sales
```
Uses a variable to calculate total sales (simplified example).

## Testing via XMLA SOAP Endpoint

You can test these queries by sending SOAP requests to `/xmla`:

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

## Testing via REST API

The server also provides REST endpoints for DAX queries:

### Execute DAX Query
```http
POST /api/dax/execute
Content-Type: application/json

{
  "query": "EVALUATE Sales",
  "catalog": "SampleCatalog",
  "dataSource": "LocalServer"
}
```

### Get Available Tables
```http
GET /api/dax/tables
```

### Get Table Columns
```http
GET /api/dax/tables/Sales/columns
```

### Validate DAX Query
```http
POST /api/dax/validate
Content-Type: application/json

{
  "query": "EVALUATE Sales"
}
```

## Response Format

DAX queries return structured XML responses with:
- Execution metadata (time, row count)
- Table structure (columns with data types)
- Row data

Example response structure:
```xml
<root xmlns="urn:schemas-microsoft-com:xml-analysis:mddataset">
  <Metadata>
    <ExecutionTime>25.50</ExecutionTime>
    <TotalRows>5</TotalRows>
  </Metadata>
  <Table Name="Sales">
    <Columns>
      <Column Name="SalesAmount" DataType="Currency" Ordinal="0"/>
      <Column Name="Quantity" DataType="Integer" Ordinal="1"/>
      <!-- ... more columns ... -->
    </Columns>
    <Rows>
      <Row>
        <C0>100.50</C0>
        <C1>2</C1>
        <!-- ... more cells ... -->
      </Row>
      <!-- ... more rows ... -->
    </Rows>
  </Table>
</root>
```

## Starting the Server

1. Build the project: `dotnet build`
2. Run the server: `dotnet run`
3. Access endpoints at `http://localhost:5000` or `https://localhost:5001`
4. Test DAX functionality via SOAP at `/xmla` or REST at `/api/dax/*`

## Supported DAX Features

The current implementation supports:
- ✅ Basic EVALUATE statements
- ✅ SUMMARIZE operations
- ✅ CALCULATETABLE with simple filters
- ✅ Table references
- ✅ Variable declarations (VAR/RETURN)
- ❌ Complex DAX functions (to be implemented)
- ❌ Relationships between tables (to be implemented)
- ❌ Time intelligence functions (to be implemented)

This is a foundational implementation that can be extended with more sophisticated DAX parsing and execution capabilities.