using System.Diagnostics;
using System.Text.RegularExpressions;
using XmlaServer.Models;

namespace XmlaServer.Services;

public class DaxService : IDaxService
{
    private readonly ILogger<DaxService> _logger;
    private readonly IDaxParser _daxParser;

    public DaxService(ILogger<DaxService> logger, IDaxParser daxParser)
    {
        _logger = logger;
        _daxParser = daxParser;
    }

    public bool IsDaxQuery(string statement)
    {
        if (string.IsNullOrWhiteSpace(statement))
            return false;

        var upperStatement = statement.Trim().ToUpperInvariant();
        
        // DAX queries typically start with EVALUATE, DEFINE, or contain DAX functions
        var daxIndicators = new[]
        {
            "EVALUATE",
            "DEFINE",
            "MEASURE",
            "VAR ",
            "RETURN",
            "SUMMARIZE(",
            "CALCULATETABLE(",
            "CALCULATE(",
            "FILTER(",
            "ALL(",
            "SUMX(",
            "AVERAGEX(",
            "COUNTROWS(",
            "RELATED(",
            "RELATEDTABLE("
        };

        return daxIndicators.Any(indicator => upperStatement.Contains(indicator));
    }

    public DaxQuery ParseDaxQuery(string statement)
    {
        var query = new DaxQuery { Query = statement.Trim() };
        
        // Use the ANTLR parser to parse the DAX query
        try
        {
            if (_daxParser.TryParse(statement, out var ast, out var errorMessage))
            {
                _logger.LogDebug("Successfully parsed DAX query into AST: {NodeType}", ast?.NodeType);
                
                // Extract metadata from AST for execution planning
                query = EnhanceQueryFromAst(query, ast!);
            }
            else
            {
                _logger.LogWarning("Failed to parse DAX query with ANTLR: {Error}", errorMessage);
                // Fall back to simple parsing for execution
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error using ANTLR parser, falling back to simple parsing");
        }
        
        return query;
    }

    private static DaxQuery EnhanceQueryFromAst(DaxQuery query, DaxQueryExpression ast)
    {
        // Extract table references for optimization
        var tableReferences = ExtractTableReferences(ast);
        if (tableReferences.Any())
        {
            query.Parameters["ReferencedTables"] = tableReferences;
        }

        // Extract column references
        var columnReferences = ExtractColumnReferences(ast);
        if (columnReferences.Any())
        {
            query.Parameters["ReferencedColumns"] = columnReferences;
        }

        // Check if query has filters for optimization
        var hasFilters = HasFilters(ast);
        query.Parameters["HasFilters"] = hasFilters;

        return query;
    }

    private static List<string> ExtractTableReferences(DaxQueryExpression ast)
    {
        var tables = new HashSet<string>();
        ExtractTableReferencesRecursive(ast, tables);
        return tables.ToList();
    }

    private static void ExtractTableReferencesRecursive(DaxNode node, HashSet<string> tables)
    {
        switch (node)
        {
            case DaxTableReference tableRef:
                tables.Add(tableRef.TableName);
                break;
            case DaxColumnReference colRef when !string.IsNullOrEmpty(colRef.TableName):
                tables.Add(colRef.TableName);
                break;
            case DaxQueryExpression query:
                if (query.DefineExpression != null) ExtractTableReferencesRecursive(query.DefineExpression, tables);
                ExtractTableReferencesRecursive(query.MainExpression, tables);
                break;
            case DaxEvaluateExpression eval:
                ExtractTableReferencesRecursive(eval.TableExpression, tables);
                if (eval.OrderByClause != null) ExtractTableReferencesRecursive(eval.OrderByClause, tables);
                break;
            case DaxFunctionCall func:
                foreach (var arg in func.Arguments) ExtractTableReferencesRecursive(arg, tables);
                break;
            case DaxBinaryOperation binary:
                ExtractTableReferencesRecursive(binary.Left, tables);
                ExtractTableReferencesRecursive(binary.Right, tables);
                break;
            // Add more cases as needed for other node types
        }
    }

    private static List<string> ExtractColumnReferences(DaxQueryExpression ast)
    {
        var columns = new HashSet<string>();
        ExtractColumnReferencesRecursive(ast, columns);
        return columns.ToList();
    }

    private static void ExtractColumnReferencesRecursive(DaxNode node, HashSet<string> columns)
    {
        switch (node)
        {
            case DaxColumnReference colRef:
                columns.Add(colRef.FullName);
                break;
            case DaxQueryExpression query:
                if (query.DefineExpression != null) ExtractColumnReferencesRecursive(query.DefineExpression, columns);
                ExtractColumnReferencesRecursive(query.MainExpression, columns);
                break;
            case DaxEvaluateExpression eval:
                ExtractColumnReferencesRecursive(eval.TableExpression, columns);
                if (eval.OrderByClause != null) ExtractColumnReferencesRecursive(eval.OrderByClause, columns);
                break;
            case DaxFunctionCall func:
                foreach (var arg in func.Arguments) ExtractColumnReferencesRecursive(arg, columns);
                break;
            case DaxBinaryOperation binary:
                ExtractColumnReferencesRecursive(binary.Left, columns);
                ExtractColumnReferencesRecursive(binary.Right, columns);
                break;
            // Add more cases as needed
        }
    }

    private static bool HasFilters(DaxQueryExpression ast)
    {
        return HasFiltersRecursive(ast);
    }

    private static bool HasFiltersRecursive(DaxNode node)
    {
        return node switch
        {
            DaxBinaryOperation binary when IsFilterOperation(binary.Operator) => true,
            DaxFunctionCall func when IsFilterFunction(func.FunctionName) => true,
            DaxQueryExpression query => (query.DefineExpression != null && HasFiltersRecursive(query.DefineExpression)) || 
                                       HasFiltersRecursive(query.MainExpression),
            DaxEvaluateExpression eval => HasFiltersRecursive(eval.TableExpression),
            DaxFunctionCall func => func.Arguments.Any(HasFiltersRecursive),
            DaxBinaryOperation binary => HasFiltersRecursive(binary.Left) || HasFiltersRecursive(binary.Right),
            _ => false
        };
    }

    private static bool IsFilterOperation(DaxBinaryOperator op)
    {
        return op is DaxBinaryOperator.Equal or DaxBinaryOperator.NotEqual or 
               DaxBinaryOperator.GreaterThan or DaxBinaryOperator.GreaterThanOrEqual or
               DaxBinaryOperator.LessThan or DaxBinaryOperator.LessThanOrEqual;
    }

    private static bool IsFilterFunction(string functionName)
    {
        var filterFunctions = new[] { "FILTER", "CALCULATETABLE", "WHERE" };
        return filterFunctions.Contains(functionName.ToUpperInvariant());
    }

    public async Task<DaxResult> ExecuteDaxAsync(DaxQuery query)
    {
        var stopwatch = Stopwatch.StartNew();
        _logger.LogInformation("Executing DAX query: {Query}", query.Query);

        try
        {
            var result = await ExecuteQueryAgainstSampleData(query);
            stopwatch.Stop();
            result.ExecutionTime = stopwatch.Elapsed;
            
            _logger.LogInformation("DAX query executed successfully in {ElapsedMs}ms, returned {RowCount} rows", 
                stopwatch.ElapsedMilliseconds, result.TotalRows);
            
            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "DAX query execution failed");
            
            return new DaxResult
            {
                Error = ex.Message,
                ExecutionTime = stopwatch.Elapsed
            };
        }
    }

    public Task<string[]> GetAvailableTablesAsync()
    {
        var tables = SampleDataModel.Tables.Keys.ToArray();
        return Task.FromResult(tables);
    }

    public Task<DaxColumn[]> GetTableColumnsAsync(string tableName)
    {
        if (SampleDataModel.Tables.TryGetValue(tableName, out var table))
        {
            return Task.FromResult(table.Columns);
        }
        
        return Task.FromResult(Array.Empty<DaxColumn>());
    }

    private async Task<DaxResult> ExecuteQueryAgainstSampleData(DaxQuery query)
    {
        // This is a simplified DAX execution engine for demonstration
        // In production, you would integrate with Analysis Services or Power BI
        
        var upperQuery = query.Query.ToUpperInvariant();
        
        if (upperQuery.Contains("EVALUATE"))
        {
            return await ExecuteEvaluateQuery(query);
        }
        else if (upperQuery.Contains("SUMMARIZE"))
        {
            return await ExecuteSummarizeQuery(query);
        }
        else if (upperQuery.Contains("CALCULATETABLE"))
        {
            return await ExecuteCalculateTableQuery(query);
        }
        else
        {
            return await ExecuteSimpleTableQuery(query);
        }
    }

    private async Task<DaxResult> ExecuteEvaluateQuery(DaxQuery query)
    {
        await Task.Delay(10); // Simulate processing time
        
        // Extract table name from EVALUATE statement
        var match = Regex.Match(query.Query, @"EVALUATE\s+(\w+)", RegexOptions.IgnoreCase);
        if (match.Success)
        {
            var tableName = match.Groups[1].Value;
            if (SampleDataModel.Tables.TryGetValue(tableName, out var sampleTable))
            {
                var daxTable = new DaxTable
                {
                    Name = tableName,
                    Columns = sampleTable.Columns,
                    Rows = sampleTable.Rows
                };

                return new DaxResult
                {
                    Tables = new[] { daxTable },
                    TotalRows = sampleTable.Rows.Length
                };
            }
        }

        throw new InvalidOperationException($"Table not found in query: {query.Query}");
    }

    private async Task<DaxResult> ExecuteSummarizeQuery(DaxQuery query)
    {
        await Task.Delay(15); // Simulate processing time
        
        // Simple SUMMARIZE implementation for Sales table
        if (query.Query.ToUpperInvariant().Contains("SALES"))
        {
            var salesTable = SampleDataModel.Tables["Sales"];
            
            // Group by ProductKey and sum SalesAmount
            var groupedData = salesTable.Rows
                .GroupBy(row => row[2]) // ProductKey
                .Select(g => new object[] 
                { 
                    g.Key, // ProductKey
                    g.Sum(row => Convert.ToDecimal(row[0])) // Total SalesAmount
                })
                .ToArray();

            var resultTable = new DaxTable
            {
                Name = "SummarizedSales",
                Columns = new[]
                {
                    new DaxColumn { Name = "ProductKey", DataType = "Integer", Ordinal = 0 },
                    new DaxColumn { Name = "TotalSales", DataType = "Currency", Ordinal = 1 }
                },
                Rows = groupedData
            };

            return new DaxResult
            {
                Tables = new[] { resultTable },
                TotalRows = groupedData.Length
            };
        }

        throw new InvalidOperationException("SUMMARIZE query not supported for this table");
    }

    private async Task<DaxResult> ExecuteCalculateTableQuery(DaxQuery query)
    {
        await Task.Delay(12); // Simulate processing time
        
        // Simple CALCULATETABLE implementation - filter Sales where SalesAmount > 100
        if (query.Query.ToUpperInvariant().Contains("SALES") && 
            query.Query.ToUpperInvariant().Contains("> 100"))
        {
            var salesTable = SampleDataModel.Tables["Sales"];
            
            var filteredRows = salesTable.Rows
                .Where(row => Convert.ToDecimal(row[0]) > 100m)
                .ToArray();

            var resultTable = new DaxTable
            {
                Name = "FilteredSales",
                Columns = salesTable.Columns,
                Rows = filteredRows
            };

            return new DaxResult
            {
                Tables = new[] { resultTable },
                TotalRows = filteredRows.Length
            };
        }

        throw new InvalidOperationException("CALCULATETABLE query not supported");
    }

    private async Task<DaxResult> ExecuteSimpleTableQuery(DaxQuery query)
    {
        await Task.Delay(5); // Simulate processing time
        
        // Try to find a table name in the query
        foreach (var tableName in SampleDataModel.Tables.Keys)
        {
            if (query.Query.ToUpperInvariant().Contains(tableName.ToUpperInvariant()))
            {
                var sampleTable = SampleDataModel.Tables[tableName];
                var daxTable = new DaxTable
                {
                    Name = tableName,
                    Columns = sampleTable.Columns,
                    Rows = sampleTable.Rows
                };

                return new DaxResult
                {
                    Tables = new[] { daxTable },
                    TotalRows = sampleTable.Rows.Length
                };
            }
        }

        throw new InvalidOperationException($"No supported operation found in query: {query.Query}");
    }
}