# PowerShell script to test DAX functionality
$baseUrl = "http://localhost:5000"

Write-Host "Testing DAX functionality in XMLA Server" -ForegroundColor Green
Write-Host "Make sure the server is running with 'dotnet run'" -ForegroundColor Yellow

# Test 1: Health Check
Write-Host "`n1. Testing Health Endpoint..." -ForegroundColor Cyan
try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/health" -Method GET
    Write-Host "✅ Health check passed" -ForegroundColor Green
    Write-Host "Status: $($response.Status), DataSources: $($response.DataSources)"
} catch {
    Write-Host "❌ Health check failed: $_" -ForegroundColor Red
}

# Test 2: Get Available Tables
Write-Host "`n2. Getting Available Tables..." -ForegroundColor Cyan
try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/dax/tables" -Method GET
    Write-Host "✅ Tables retrieved successfully" -ForegroundColor Green
    Write-Host "Available tables: $($response.Tables -join ', ')"
} catch {
    Write-Host "❌ Failed to get tables: $_" -ForegroundColor Red
}

# Test 3: Get Table Columns
Write-Host "`n3. Getting Sales Table Columns..." -ForegroundColor Cyan
try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/dax/tables/Sales/columns" -Method GET
    Write-Host "✅ Sales columns retrieved successfully" -ForegroundColor Green
    foreach ($column in $response.Columns) {
        Write-Host "  - $($column.Name) ($($column.DataType))"
    }
} catch {
    Write-Host "❌ Failed to get Sales columns: $_" -ForegroundColor Red
}

# Test 4: Validate DAX Query
Write-Host "`n4. Validating DAX Query..." -ForegroundColor Cyan
$validateRequest = @{
    Query = "EVALUATE Sales"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/dax/validate" -Method POST -Body $validateRequest -ContentType "application/json"
    Write-Host "✅ DAX validation successful" -ForegroundColor Green
    Write-Host "Valid: $($response.Valid), Type: $($response.QueryType)"
} catch {
    Write-Host "❌ DAX validation failed: $_" -ForegroundColor Red
}

# Test 5: Execute Simple DAX Query
Write-Host "`n5. Executing DAX Query: EVALUATE Sales..." -ForegroundColor Cyan
$daxRequest = @{
    Query = "EVALUATE Sales"
    Catalog = "SampleCatalog"
    DataSource = "LocalServer"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/dax/execute" -Method POST -Body $daxRequest -ContentType "application/json"
    Write-Host "✅ DAX execution successful" -ForegroundColor Green
    Write-Host "Execution time: $($response.ExecutionTimeMs) ms"
    Write-Host "Total rows: $($response.TotalRows)"
    Write-Host "Tables returned: $($response.Tables.Length)"
    if ($response.Tables.Length -gt 0) {
        Write-Host "First table: $($response.Tables[0].Name) with $($response.Tables[0].Columns.Length) columns"
    }
} catch {
    Write-Host "❌ DAX execution failed: $_" -ForegroundColor Red
}

# Test 6: Execute SUMMARIZE Query
Write-Host "`n6. Executing SUMMARIZE DAX Query..." -ForegroundColor Cyan
$summarizeRequest = @{
    Query = "SUMMARIZE(Sales, Sales[ProductKey], `"Total`", SUM(Sales[Amount]))"
    Catalog = "SampleCatalog"
    DataSource = "LocalServer"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/dax/execute" -Method POST -Body $summarizeRequest -ContentType "application/json"
    Write-Host "✅ SUMMARIZE execution successful" -ForegroundColor Green
    Write-Host "Execution time: $($response.ExecutionTimeMs) ms"
    Write-Host "Total rows: $($response.TotalRows)"
    Write-Host "Result table: $($response.Tables[0].Name)"
} catch {
    Write-Host "❌ SUMMARIZE execution failed: $_" -ForegroundColor Red
}

# Test 7: Execute CALCULATETABLE Query
Write-Host "`n7. Executing CALCULATETABLE DAX Query..." -ForegroundColor Cyan
$calculateRequest = @{
    Query = "CALCULATETABLE(Sales, Sales[SalesAmount] > 100)"
    Catalog = "SampleCatalog"
    DataSource = "LocalServer"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/dax/execute" -Method POST -Body $calculateRequest -ContentType "application/json"
    Write-Host "✅ CALCULATETABLE execution successful" -ForegroundColor Green
    Write-Host "Execution time: $($response.ExecutionTimeMs) ms"
    Write-Host "Total rows (filtered): $($response.TotalRows)"
    Write-Host "Result table: $($response.Tables[0].Name)"
} catch {
    Write-Host "❌ CALCULATETABLE execution failed: $_" -ForegroundColor Red
}

# Test 8: XMLA SOAP Test
Write-Host "`n8. Testing XMLA SOAP Endpoint..." -ForegroundColor Cyan
$soapBody = @"
<?xml version="1.0" encoding="utf-8"?>
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
  <soap:Body>
    <Execute xmlns="urn:schemas-microsoft-com:xml-analysis">
      <Command>
        <Statement>EVALUATE Products</Statement>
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
"@

try {
    $response = Invoke-WebRequest -Uri "$baseUrl/xmla" -Method POST -Body $soapBody -ContentType "text/xml"
    if ($response.StatusCode -eq 200) {
        Write-Host "✅ XMLA SOAP execution successful" -ForegroundColor Green
        Write-Host "Response length: $($response.Content.Length) characters"
        # Check if response contains table data
        if ($response.Content -like "*<Table*") {
            Write-Host "✅ Response contains table data" -ForegroundColor Green
        }
    }
} catch {
    Write-Host "❌ XMLA SOAP execution failed: $_" -ForegroundColor Red
}

Write-Host "`nDAX Testing Complete!" -ForegroundColor Green
Write-Host "Check the server logs for detailed execution information." -ForegroundColor Yellow