namespace XmlaServer.Models;

// Base classes for DAX Abstract Syntax Tree
public abstract class DaxNode
{
    public string NodeType => GetType().Name;
}

public abstract class DaxExpression : DaxNode
{
}

public abstract class DaxTableExpression : DaxExpression
{
}

// Root query expression
public class DaxQueryExpression : DaxExpression
{
    public DaxDefineExpression? DefineExpression { get; set; }
    public DaxExpression MainExpression { get; set; } = null!;
}

// DEFINE expression
public class DaxDefineExpression : DaxExpression
{
    public List<DaxDefineItem> Items { get; set; } = new();
}

public abstract class DaxDefineItem : DaxNode
{
}

public class DaxMeasureDefinition : DaxDefineItem
{
    public string TableName { get; set; } = string.Empty;
    public string MeasureName { get; set; } = string.Empty;
    public DaxExpression Expression { get; set; } = null!;
}

public class DaxVariableDefinition : DaxDefineItem
{
    public string VariableName { get; set; } = string.Empty;
    public DaxExpression Expression { get; set; } = null!;
}

// EVALUATE expression
public class DaxEvaluateExpression : DaxExpression
{
    public DaxTableExpression TableExpression { get; set; } = null!;
    public DaxOrderByClause? OrderByClause { get; set; }
}

// RETURN expression
public class DaxReturnExpression : DaxExpression
{
    public DaxExpression Expression { get; set; } = null!;
}

// Table expressions
public class DaxTableReference : DaxTableExpression
{
    public string TableName { get; set; } = string.Empty;
}

public class DaxFunctionCall : DaxTableExpression
{
    public string FunctionName { get; set; } = string.Empty;
    public List<DaxExpression> Arguments { get; set; } = new();
}

// Column reference
public class DaxColumnReference : DaxExpression
{
    public string? TableName { get; set; }
    public string ColumnName { get; set; } = string.Empty;
    
    public string FullName => TableName != null ? $"{TableName}[{ColumnName}]" : $"[{ColumnName}]";
}

// Variable reference
public class DaxVariableReference : DaxExpression
{
    public string VariableName { get; set; } = string.Empty;
}

// Binary operations
public class DaxBinaryOperation : DaxExpression
{
    public DaxExpression Left { get; set; } = null!;
    public DaxBinaryOperator Operator { get; set; }
    public DaxExpression Right { get; set; } = null!;
}

public enum DaxBinaryOperator
{
    // Comparison
    Equal,
    NotEqual,
    LessThan,
    LessThanOrEqual,
    GreaterThan,
    GreaterThanOrEqual,
    
    // Arithmetic
    Add,
    Subtract,
    Multiply,
    Divide,
    Modulo,
    
    // Logical
    And,
    Or
}

// Unary operations
public class DaxUnaryOperation : DaxExpression
{
    public DaxUnaryOperator Operator { get; set; }
    public DaxExpression Expression { get; set; } = null!;
}

public enum DaxUnaryOperator
{
    Not,
    UnaryMinus,
    UnaryPlus
}

// Literals
public abstract class DaxLiteral : DaxExpression
{
}

public class DaxNumberLiteral : DaxLiteral
{
    public decimal Value { get; set; }
}

public class DaxStringLiteral : DaxLiteral
{
    public string Value { get; set; } = string.Empty;
}

public class DaxBooleanLiteral : DaxLiteral
{
    public bool Value { get; set; }
}

public class DaxDateLiteral : DaxLiteral
{
    public DateTime Value { get; set; }
}

// ORDER BY clause
public class DaxOrderByClause : DaxNode
{
    public List<DaxOrderByItem> Items { get; set; } = new();
}

public class DaxOrderByItem : DaxNode
{
    public DaxExpression Expression { get; set; } = null!;
    public DaxSortDirection Direction { get; set; } = DaxSortDirection.Ascending;
}

public enum DaxSortDirection
{
    Ascending,
    Descending
}

// Parenthesized expression
public class DaxParenthesizedExpression : DaxExpression
{
    public DaxExpression Expression { get; set; } = null!;
}