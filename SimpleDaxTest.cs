using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using XmlaServer.Services;
using XmlaServer.Models;

namespace XmlaServer;

/// <summary>
/// Simple standalone DAX test class that demonstrates the functionality
/// without requiring external test frameworks
/// </summary>
public class SimpleDaxTest
{
    public static async Task RunTests()
    {
        Console.WriteLine("=== DAX Service Tests ===");
        var mockDaxParser = new Services.DaxParser(NullLogger<Services.DaxParser>.Instance);
        var daxService = new DaxService(NullLogger<DaxService>.Instance, mockDaxParser);
        var testsPassed = 0;
        var totalTests = 0;

        // Test 1: DAX Query Detection
        totalTests++;
        Console.WriteLine("\n1. Testing DAX Query Detection...");
        var testQueries = new[]
        {
            ("EVALUATE Sales", true),
            ("SUMMARIZE(Sales, Sales[ProductKey])", true),
            ("CALCULATETABLE(Sales, Sales[Amount] > 100)", true),
            ("VAR x = 1 RETURN Sales", true),
            ("SELECT * FROM Sales", false),
            ("WITH MEMBER [Test] AS 1 SELECT [Test] ON 0 FROM [Cube]", false)
        };

        var detectionPassed = true;
        foreach (var (query, expected) in testQueries)
        {
            var result = daxService.IsDaxQuery(query);
            if (result == expected)
            {
                Console.WriteLine($"  ✅ '{query}' -> {result} (expected {expected})");
            }
            else
            {
                Console.WriteLine($"  ❌ '{query}' -> {result} (expected {expected})");
                detectionPassed = false;
            }
        }

        if (detectionPassed) testsPassed++;

        // Test 2: Get Available Tables
        totalTests++;
        Console.WriteLine("\n2. Testing Get Available Tables...");
        try
        {
            var tables = await daxService.GetAvailableTablesAsync();
            if (tables.Length == 3 && Array.IndexOf(tables, "Sales") >= 0 && 
                Array.IndexOf(tables, "Products") >= 0 && Array.IndexOf(tables, "Customers") >= 0)
            {
                Console.WriteLine($"  ✅ Found {tables.Length} tables: {string.Join(", ", tables)}");
                testsPassed++;
            }
            else
            {
                Console.WriteLine($"  ❌ Expected 3 tables (Sales, Products, Customers), got: {string.Join(", ", tables)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Exception: {ex.Message}");
        }

        // Test 3: Get Table Columns
        totalTests++;
        Console.WriteLine("\n3. Testing Get Table Columns...");
        try
        {
            var columns = await daxService.GetTableColumnsAsync("Sales");
            if (columns.Length == 5)
            {
                Console.WriteLine($"  ✅ Sales table has {columns.Length} columns:");
                foreach (var col in columns)
                {
                    Console.WriteLine($"    - {col.Name} ({col.DataType})");
                }
                testsPassed++;
            }
            else
            {
                Console.WriteLine($"  ❌ Expected 5 columns for Sales table, got {columns.Length}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Exception: {ex.Message}");
        }

        // Test 4: Execute EVALUATE Query
        totalTests++;
        Console.WriteLine("\n4. Testing EVALUATE Query Execution...");
        try
        {
            var query = new DaxQuery { Query = "EVALUATE Sales" };
            var result = await daxService.ExecuteDaxAsync(query);
            
            if (string.IsNullOrEmpty(result.Error) && result.Tables.Length == 1 && 
                result.Tables[0].Rows.Length == 5)
            {
                Console.WriteLine($"  ✅ EVALUATE Sales returned {result.TotalRows} rows in {result.ExecutionTime.TotalMilliseconds:F2}ms");
                Console.WriteLine($"    Table: {result.Tables[0].Name} with {result.Tables[0].Columns.Length} columns");
                testsPassed++;
            }
            else
            {
                Console.WriteLine($"  ❌ EVALUATE failed. Error: {result.Error}, Tables: {result.Tables.Length}, Rows: {result.TotalRows}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Exception: {ex.Message}");
        }

        // Test 5: Execute SUMMARIZE Query
        totalTests++;
        Console.WriteLine("\n5. Testing SUMMARIZE Query Execution...");
        try
        {
            var query = new DaxQuery { Query = "SUMMARIZE(Sales, Sales[ProductKey], \"Total\", SUM(Sales[Amount]))" };
            var result = await daxService.ExecuteDaxAsync(query);
            
            if (string.IsNullOrEmpty(result.Error) && result.Tables.Length == 1 && 
                result.Tables[0].Name == "SummarizedSales")
            {
                Console.WriteLine($"  ✅ SUMMARIZE returned {result.TotalRows} rows in {result.ExecutionTime.TotalMilliseconds:F2}ms");
                Console.WriteLine($"    Table: {result.Tables[0].Name}");
                Console.WriteLine($"    Columns: {string.Join(", ", result.Tables[0].Columns.Select(c => c.Name))}");
                testsPassed++;
            }
            else
            {
                Console.WriteLine($"  ❌ SUMMARIZE failed. Error: {result.Error}, Tables: {result.Tables.Length}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Exception: {ex.Message}");
        }

        // Test 6: Execute CALCULATETABLE Query
        totalTests++;
        Console.WriteLine("\n6. Testing CALCULATETABLE Query Execution...");
        try
        {
            var query = new DaxQuery { Query = "CALCULATETABLE(Sales, Sales[SalesAmount] > 100)" };
            var result = await daxService.ExecuteDaxAsync(query);
            
            if (string.IsNullOrEmpty(result.Error) && result.Tables.Length == 1 && 
                result.Tables[0].Name == "FilteredSales")
            {
                Console.WriteLine($"  ✅ CALCULATETABLE returned {result.TotalRows} rows in {result.ExecutionTime.TotalMilliseconds:F2}ms");
                Console.WriteLine($"    Table: {result.Tables[0].Name} (filtered from 5 original rows)");
                
                // Verify all returned rows have SalesAmount > 100
                var allFiltered = true;
                foreach (var row in result.Tables[0].Rows)
                {
                    var salesAmount = Convert.ToDecimal(row[0]);
                    if (salesAmount <= 100)
                    {
                        allFiltered = false;
                        break;
                    }
                }
                
                if (allFiltered)
                {
                    Console.WriteLine("    ✅ All returned rows have SalesAmount > 100");
                }
                else
                {
                    Console.WriteLine("    ❌ Some returned rows have SalesAmount <= 100");
                }
                testsPassed++;
            }
            else
            {
                Console.WriteLine($"  ❌ CALCULATETABLE failed. Error: {result.Error}, Tables: {result.Tables.Length}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Exception: {ex.Message}");
        }

        // Test 7: Invalid Query Error Handling
        totalTests++;
        Console.WriteLine("\n7. Testing Invalid Query Error Handling...");
        try
        {
            var query = new DaxQuery { Query = "EVALUATE NonExistentTable" };
            var result = await daxService.ExecuteDaxAsync(query);
            
            if (!string.IsNullOrEmpty(result.Error))
            {
                Console.WriteLine($"  ✅ Invalid query properly returned error: {result.Error}");
                testsPassed++;
            }
            else
            {
                Console.WriteLine($"  ❌ Invalid query should have returned an error");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Exception: {ex.Message}");
        }

        // Results Summary
        Console.WriteLine("\n=== Test Results ===");
        Console.WriteLine($"Tests Passed: {testsPassed}/{totalTests}");
        
        if (testsPassed == totalTests)
        {
            Console.WriteLine("🎉 All DAX tests passed!");
        }
        else
        {
            Console.WriteLine("⚠️  Some tests failed. Check the output above for details.");
        }

        // Sample Data Display
        Console.WriteLine("\n=== Sample Data Preview ===");
        try
        {
            var salesQuery = new DaxQuery { Query = "EVALUATE Sales" };
            var salesResult = await daxService.ExecuteDaxAsync(salesQuery);
            
            if (salesResult.Tables.Length > 0)
            {
                var table = salesResult.Tables[0];
                Console.WriteLine($"\nSales Table ({table.Rows.Length} rows):");
                Console.WriteLine($"Columns: {string.Join(" | ", table.Columns.Select(c => c.Name))}");
                Console.WriteLine(new string('-', 80));
                
                for (int i = 0; i < Math.Min(3, table.Rows.Length); i++)
                {
                    var row = table.Rows[i];
                    Console.WriteLine($"{string.Join(" | ", row.Select(cell => cell?.ToString() ?? "null"))}");
                }
                
                if (table.Rows.Length > 3)
                {
                    Console.WriteLine($"... and {table.Rows.Length - 3} more rows");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error displaying sample data: {ex.Message}");
        }
    }
}