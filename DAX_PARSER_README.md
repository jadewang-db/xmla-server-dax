# DAX ANTLR Parser

This project includes a complete DAX (Data Analysis Expressions) parser built with ANTLR4. The parser can analyze DAX queries and generate Abstract Syntax Trees (AST) for further processing.

## 🎯 Features

- **Complete ANTLR4 Grammar** - Comprehensive DAX language support
- **AST Generation** - Full Abstract Syntax Tree representation
- **Error Handling** - Detailed syntax error reporting
- **Query Analysis** - Extract table/column references and optimization hints
- **Integration Ready** - Seamlessly integrates with the XMLA server

## 📝 Supported DAX Constructs

### Core Expressions
- ✅ `EVALUATE` - Table evaluation
- ✅ `DEFINE` - Measure and variable definitions
- ✅ `VAR`/`RETURN` - Variable declarations
- ✅ `ORDER BY` - Result ordering

### Table Functions
- ✅ `SUMMARIZE` - Data aggregation
- ✅ `CALCULATETABLE` - Filtered table calculations
- ✅ `FILTER` - Row filtering
- ✅ Function calls with arguments

### Expressions
- ✅ Column references: `Table[Column]`, `[Column]`
- ✅ Table references: `TableName`
- ✅ Literals: numbers, strings, booleans, dates
- ✅ Binary operations: `=`, `<>`, `>`, `<`, `>=`, `<=`, `+`, `-`, `*`, `/`, `%`
- ✅ Logical operations: `AND`, `OR`, `NOT`
- ✅ Parenthesized expressions

### Advanced Features
- ✅ Case-insensitive keywords
- ✅ Nested function calls
- ✅ Complex filter expressions
- ✅ String literals with proper escaping
- ✅ Date literals with `DATE()` function

## 🛠 Grammar File Structure

The grammar is defined in `/Grammar/DAX.g4` and includes:

```antlr
grammar DAX;

// Entry point
daxExpression: queryExpression EOF ;

// Main structures
queryExpression: defineExpression? evaluateExpression
               | defineExpression? returnExpression ;

// Core expressions
evaluateExpression: EVALUATE tableExpression orderByClause? ;
tableExpression: tableName | functionCall | '(' tableExpression ')' ;
functionCall: functionName '(' argumentList? ')' ;
```

## 🏗 AST Model Classes

The parser generates a rich AST with these main node types:

### Core Nodes
- `DaxQueryExpression` - Root query node
- `DaxEvaluateExpression` - EVALUATE statements
- `DaxDefineExpression` - DEFINE blocks
- `DaxReturnExpression` - RETURN statements

### Table Expressions
- `DaxTableReference` - Direct table references
- `DaxFunctionCall` - Function invocations
- `DaxColumnReference` - Column references

### Literals & Operations
- `DaxNumberLiteral`, `DaxStringLiteral`, `DaxBooleanLiteral`, `DaxDateLiteral`
- `DaxBinaryOperation` - Arithmetic, comparison, logical operations
- `DaxUnaryOperation` - NOT, unary minus/plus

## 🚀 Usage Examples

### Basic Parsing

```csharp
var daxParser = new DaxParser(logger);

if (daxParser.TryParse("EVALUATE Sales", out var ast, out var error))
{
    Console.WriteLine($"Parsed successfully: {ast.NodeType}");
    // Process the AST...
}
else
{
    Console.WriteLine($"Parse error: {error}");
}
```

### Integration with DaxService

```csharp
// The DaxService automatically uses the parser
var daxService = new DaxService(logger, daxParser);
var query = daxService.ParseDaxQuery("EVALUATE Sales");

// Enhanced query includes AST-derived metadata
var referencedTables = query.Parameters["ReferencedTables"] as List<string>;
var hasFilters = (bool)query.Parameters["HasFilters"];
```

## 📊 Sample Query Parsing

### Query: `EVALUATE Sales`
```
└─ DaxQueryExpression
   └─ MainExpression:
      └─ DaxEvaluateExpression
         └─ TableExpression:
            └─ DaxTableReference
               └─ TableName: Sales
```

### Query: `SUMMARIZE(Sales, Sales[ProductKey], "Total", SUM(Sales[SalesAmount]))`
```
└─ DaxQueryExpression
   └─ MainExpression:
      └─ DaxEvaluateExpression
         └─ TableExpression:
            └─ DaxFunctionCall
               ├─ FunctionName: SUMMARIZE
               └─ Arguments (4):
                  ├─ DaxTableReference (Sales)
                  ├─ DaxColumnReference (Sales[ProductKey])
                  ├─ DaxStringLiteral ("Total")
                  └─ DaxFunctionCall (SUM)
```

### Query: `CALCULATETABLE(Sales, Sales[SalesAmount] > 100)`
```
└─ DaxQueryExpression
   └─ MainExpression:
      └─ DaxEvaluateExpression
         └─ TableExpression:
            └─ DaxFunctionCall
               ├─ FunctionName: CALCULATETABLE
               └─ Arguments (2):
                  ├─ DaxTableReference (Sales)
                  └─ DaxBinaryOperation
                     ├─ Operator: GreaterThan
                     ├─ Left: DaxColumnReference (Sales[SalesAmount])
                     └─ Right: DaxNumberLiteral (100)
```

## 🧪 Testing

### Unit Tests
Run the parser tests with:
```csharp
await DaxParserTest.RunParserTests();
```

### Test Console
Use the simple console test:
```csharp
TestDaxParser.Main();
```

### Test Queries Supported
- ✅ `EVALUATE Sales`
- ✅ `EVALUATE Products`
- ✅ `SUMMARIZE(Sales, Sales[ProductKey], "Total", SUM(Sales[SalesAmount]))`
- ✅ `CALCULATETABLE(Sales, Sales[SalesAmount] > 100)`
- ✅ `VAR TotalSales = SUM(Sales[SalesAmount]) RETURN Sales`
- ✅ `DEFINE MEASURE Sales[TotalAmount] = SUM(Sales[SalesAmount]) EVALUATE Sales`
- ✅ `EVALUATE FILTER(Sales, Sales[Quantity] > 1)`
- ✅ `EVALUATE Sales ORDER BY Sales[SalesAmount] DESC`

## ⚡ Performance & Optimization

The parser provides optimization metadata:
- **Referenced Tables** - List of tables used in the query
- **Referenced Columns** - List of columns accessed
- **Has Filters** - Whether the query contains filter operations
- **AST Analysis** - Deep structural analysis for execution planning

## 🔧 Extension Points

### Adding New Functions
1. Add function keywords to the lexer in `DAX.g4`
2. Update function detection in `IsFilterFunction()` if needed
3. Extend AST traversal methods for new function types

### Custom AST Visitors
Implement `DAXBaseVisitor<T>` for custom AST processing:

```csharp
public class CustomDaxVisitor : DAXBaseVisitor<MyResult>
{
    public override MyResult VisitFunctionCall(DAXParser.FunctionCallContext context)
    {
        // Custom function call processing
        return base.VisitFunctionCall(context);
    }
}
```

## 📚 References

- [ANTLR4 Documentation](https://www.antlr.org/)
- [DAX Language Reference](https://docs.microsoft.com/en-us/dax/)
- [XMLA Specification](https://docs.microsoft.com/en-us/analysis-services/xmla/)

This parser provides a solid foundation for DAX query analysis and can be extended to support additional language features as needed.