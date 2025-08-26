namespace XmlaServer.Models;

public class DaxQuery
{
    public string Query { get; set; } = string.Empty;
    public string? DataSource { get; set; }
    public string? Catalog { get; set; }
    public Dictionary<string, object> Parameters { get; set; } = new();
}

public class DaxResult
{
    public DaxTable[] Tables { get; set; } = Array.Empty<DaxTable>();
    public string? Error { get; set; }
    public TimeSpan ExecutionTime { get; set; }
    public int TotalRows { get; set; }
}

public class DaxTable
{
    public string Name { get; set; } = string.Empty;
    public DaxColumn[] Columns { get; set; } = Array.Empty<DaxColumn>();
    public object[][] Rows { get; set; } = Array.Empty<object[]>();
}

public class DaxColumn
{
    public string Name { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public int Ordinal { get; set; }
}

public class SampleDataModel
{
    public static readonly Dictionary<string, SampleTable> Tables = new()
    {
        ["Sales"] = new SampleTable
        {
            Name = "Sales",
            Columns = new[]
            {
                new DaxColumn { Name = "SalesAmount", DataType = "Currency", Ordinal = 0 },
                new DaxColumn { Name = "Quantity", DataType = "Integer", Ordinal = 1 },
                new DaxColumn { Name = "ProductKey", DataType = "Integer", Ordinal = 2 },
                new DaxColumn { Name = "DateKey", DataType = "DateTime", Ordinal = 3 },
                new DaxColumn { Name = "CustomerKey", DataType = "Integer", Ordinal = 4 }
            },
            Rows = new object[][]
            {
                new object[] { 100.50m, 2, 1, new DateTime(2024, 1, 15), 101 },
                new object[] { 250.75m, 5, 2, new DateTime(2024, 1, 16), 102 },
                new object[] { 75.25m, 1, 1, new DateTime(2024, 1, 17), 103 },
                new object[] { 300.00m, 3, 3, new DateTime(2024, 1, 18), 101 },
                new object[] { 150.80m, 2, 2, new DateTime(2024, 1, 19), 104 }
            }
        },
        ["Products"] = new SampleTable
        {
            Name = "Products",
            Columns = new[]
            {
                new DaxColumn { Name = "ProductKey", DataType = "Integer", Ordinal = 0 },
                new DaxColumn { Name = "ProductName", DataType = "String", Ordinal = 1 },
                new DaxColumn { Name = "Category", DataType = "String", Ordinal = 2 },
                new DaxColumn { Name = "UnitPrice", DataType = "Currency", Ordinal = 3 }
            },
            Rows = new object[][]
            {
                new object[] { 1, "Laptop", "Electronics", 50.25m },
                new object[] { 2, "Mouse", "Electronics", 50.15m },
                new object[] { 3, "Keyboard", "Electronics", 100.00m }
            }
        },
        ["Customers"] = new SampleTable
        {
            Name = "Customers",
            Columns = new[]
            {
                new DaxColumn { Name = "CustomerKey", DataType = "Integer", Ordinal = 0 },
                new DaxColumn { Name = "CustomerName", DataType = "String", Ordinal = 1 },
                new DaxColumn { Name = "City", DataType = "String", Ordinal = 2 },
                new DaxColumn { Name = "Country", DataType = "String", Ordinal = 3 }
            },
            Rows = new object[][]
            {
                new object[] { 101, "John Doe", "New York", "USA" },
                new object[] { 102, "Jane Smith", "London", "UK" },
                new object[] { 103, "Bob Johnson", "Toronto", "Canada" },
                new object[] { 104, "Alice Brown", "Sydney", "Australia" }
            }
        }
    };
}

public class SampleTable
{
    public string Name { get; set; } = string.Empty;
    public DaxColumn[] Columns { get; set; } = Array.Empty<DaxColumn>();
    public object[][] Rows { get; set; } = Array.Empty<object[]>();
}