#!/bin/bash

# Bash script to test DAX functionality
BASE_URL="http://localhost:5000"

echo -e "\033[32mTesting DAX functionality in XMLA Server\033[0m"
echo -e "\033[33mMake sure the server is running with 'dotnet run'\033[0m"

# Test 1: Health Check
echo -e "\n\033[36m1. Testing Health Endpoint...\033[0m"
if curl -s "$BASE_URL/api/health" > /dev/null; then
    echo -e "✅ \033[32mHealth check passed\033[0m"
    curl -s "$BASE_URL/api/health" | python3 -m json.tool 2>/dev/null || echo "Health endpoint responded"
else
    echo -e "❌ \033[31mHealth check failed\033[0m"
fi

# Test 2: Get Available Tables
echo -e "\n\033[36m2. Getting Available Tables...\033[0m"
TABLES_RESPONSE=$(curl -s "$BASE_URL/api/dax/tables")
if [ $? -eq 0 ]; then
    echo -e "✅ \033[32mTables retrieved successfully\033[0m"
    echo "$TABLES_RESPONSE" | python3 -m json.tool 2>/dev/null || echo "$TABLES_RESPONSE"
else
    echo -e "❌ \033[31mFailed to get tables\033[0m"
fi

# Test 3: Get Table Columns
echo -e "\n\033[36m3. Getting Sales Table Columns...\033[0m"
COLUMNS_RESPONSE=$(curl -s "$BASE_URL/api/dax/tables/Sales/columns")
if [ $? -eq 0 ]; then
    echo -e "✅ \033[32mSales columns retrieved successfully\033[0m"
    echo "$COLUMNS_RESPONSE" | python3 -m json.tool 2>/dev/null || echo "$COLUMNS_RESPONSE"
else
    echo -e "❌ \033[31mFailed to get Sales columns\033[0m"
fi

# Test 4: Validate DAX Query
echo -e "\n\033[36m4. Validating DAX Query...\033[0m"
VALIDATE_RESPONSE=$(curl -s -X POST "$BASE_URL/api/dax/validate" \
  -H "Content-Type: application/json" \
  -d '{"query": "EVALUATE Sales"}')
if [ $? -eq 0 ]; then
    echo -e "✅ \033[32mDAX validation successful\033[0m"
    echo "$VALIDATE_RESPONSE" | python3 -m json.tool 2>/dev/null || echo "$VALIDATE_RESPONSE"
else
    echo -e "❌ \033[31mDAX validation failed\033[0m"
fi

# Test 5: Execute Simple DAX Query
echo -e "\n\033[36m5. Executing DAX Query: EVALUATE Sales...\033[0m"
EXECUTE_RESPONSE=$(curl -s -X POST "$BASE_URL/api/dax/execute" \
  -H "Content-Type: application/json" \
  -d '{"query": "EVALUATE Sales", "catalog": "SampleCatalog", "dataSource": "LocalServer"}')
if [ $? -eq 0 ] && [[ "$EXECUTE_RESPONSE" == *"Success"* ]]; then
    echo -e "✅ \033[32mDAX execution successful\033[0m"
    echo "$EXECUTE_RESPONSE" | python3 -m json.tool 2>/dev/null | head -20
    echo "..."
else
    echo -e "❌ \033[31mDAX execution failed\033[0m"
    echo "$EXECUTE_RESPONSE"
fi

# Test 6: Execute SUMMARIZE Query
echo -e "\n\033[36m6. Executing SUMMARIZE DAX Query...\033[0m"
SUMMARIZE_RESPONSE=$(curl -s -X POST "$BASE_URL/api/dax/execute" \
  -H "Content-Type: application/json" \
  -d '{"query": "SUMMARIZE(Sales, Sales[ProductKey], \"Total\", SUM(Sales[Amount]))", "catalog": "SampleCatalog", "dataSource": "LocalServer"}')
if [ $? -eq 0 ] && [[ "$SUMMARIZE_RESPONSE" == *"Success"* ]]; then
    echo -e "✅ \033[32mSUMMARIZE execution successful\033[0m"
    echo "$SUMMARIZE_RESPONSE" | python3 -m json.tool 2>/dev/null | head -15
else
    echo -e "❌ \033[31mSUMMARIZE execution failed\033[0m"
    echo "$SUMMARIZE_RESPONSE"
fi

# Test 7: Execute CALCULATETABLE Query
echo -e "\n\033[36m7. Executing CALCULATETABLE DAX Query...\033[0m"
CALCULATE_RESPONSE=$(curl -s -X POST "$BASE_URL/api/dax/execute" \
  -H "Content-Type: application/json" \
  -d '{"query": "CALCULATETABLE(Sales, Sales[SalesAmount] > 100)", "catalog": "SampleCatalog", "dataSource": "LocalServer"}')
if [ $? -eq 0 ] && [[ "$CALCULATE_RESPONSE" == *"Success"* ]]; then
    echo -e "✅ \033[32mCALCULATETABLE execution successful\033[0m"
    echo "$CALCULATE_RESPONSE" | python3 -m json.tool 2>/dev/null | head -15
else
    echo -e "❌ \033[31mCALCULATETABLE execution failed\033[0m"
    echo "$CALCULATE_RESPONSE"
fi

# Test 8: XMLA SOAP Test
echo -e "\n\033[36m8. Testing XMLA SOAP Endpoint...\033[0m"
SOAP_RESPONSE=$(curl -s -X POST "$BASE_URL/xmla" \
  -H "Content-Type: text/xml" \
  -d '<?xml version="1.0" encoding="utf-8"?>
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
</soap:Envelope>')

if [ $? -eq 0 ] && [[ "$SOAP_RESPONSE" == *"<Table"* ]]; then
    echo -e "✅ \033[32mXMLA SOAP execution successful\033[0m"
    echo "Response length: ${#SOAP_RESPONSE} characters"
    echo -e "✅ \033[32mResponse contains table data\033[0m"
else
    echo -e "❌ \033[31mXMLA SOAP execution failed\033[0m"
    echo "Response: ${SOAP_RESPONSE:0:500}..."
fi

echo -e "\n\033[32mDAX Testing Complete!\033[0m"
echo -e "\033[33mCheck the server logs for detailed execution information.\033[0m"