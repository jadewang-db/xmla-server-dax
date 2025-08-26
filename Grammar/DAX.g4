grammar DAX;

// Entry point for DAX expressions
daxExpression
    : queryExpression EOF
    ;

// Main query expression
queryExpression
    : defineExpression? evaluateExpression
    | defineExpression? returnExpression
    ;

// DEFINE expression for measures and variables
defineExpression
    : DEFINE defineItem+
    ;

defineItem
    : measureDefinition
    | variableDefinition
    ;

measureDefinition
    : MEASURE tableName '[' measureName ']' '=' expression
    ;

variableDefinition
    : VAR variableName '=' expression
    ;

// EVALUATE expression
evaluateExpression
    : EVALUATE tableExpression orderByClause?
    ;

// RETURN expression (used with VAR)
returnExpression
    : RETURN expression
    ;

// Table expressions
tableExpression
    : tableName                                                     # TableReference
    | functionCall                                                  # FunctionTable
    | '(' tableExpression ')'                                       # ParenthesizedTable
    ;

// Function calls
functionCall
    : functionName '(' argumentList? ')'
    ;

argumentList
    : expression (',' expression)*
    ;

// Expressions
expression
    : tableExpression                                               # TableExpr
    | columnReference                                               # ColumnExpr
    | literal                                                       # LiteralExpr
    | functionCall                                                  # FunctionExpr
    | variableName                                                  # VariableExpr
    | '(' expression ')'                                            # ParenthesizedExpr
    | expression comparisonOperator expression                      # ComparisonExpr
    | expression arithmeticOperator expression                      # ArithmeticExpr
    | expression logicalOperator expression                         # LogicalExpr
    | NOT expression                                                # NotExpr
    ;

// Column reference
columnReference
    : tableName '[' columnName ']'
    | '[' columnName ']'
    ;

// ORDER BY clause
orderByClause
    : ORDER BY orderByItem (',' orderByItem)*
    ;

orderByItem
    : expression (ASC | DESC)?
    ;

// Operators
comparisonOperator
    : '=' | '<>' | '!=' | '<' | '<=' | '>' | '>='
    ;

arithmeticOperator
    : '+' | '-' | '*' | '/' | '%'
    ;

logicalOperator
    : AND | OR
    ;

// Literals
literal
    : numberLiteral
    | stringLiteral
    | booleanLiteral
    | dateLiteral
    ;

numberLiteral
    : INTEGER
    | DECIMAL
    ;

stringLiteral
    : STRING
    ;

booleanLiteral
    : TRUE | FALSE
    ;

dateLiteral
    : DATE '(' STRING ')'
    ;

// Identifiers
tableName : IDENTIFIER ;
columnName : IDENTIFIER | STRING ;
measureName : IDENTIFIER | STRING ;
variableName : IDENTIFIER ;
functionName : IDENTIFIER ;

// Keywords (case-insensitive)
DEFINE : D E F I N E ;
EVALUATE : E V A L U A T E ;
MEASURE : M E A S U R E ;
VAR : V A R ;
RETURN : R E T U R N ;
ORDER : O R D E R ;
BY : B Y ;
ASC : A S C ;
DESC : D E S C ;
AND : A N D ;
OR : O R ;
NOT : N O T ;
TRUE : T R U E ;
FALSE : F A L S E ;
DATE : D A T E ;

// Common DAX function names (case-insensitive)
SUMMARIZE : S U M M A R I Z E ;
CALCULATETABLE : C A L C U L A T E T A B L E ;
CALCULATE : C A L C U L A T E ;
FILTER : F I L T E R ;
ALL : A L L ;
ALLEXCEPT : A L L E X C E P T ;
DISTINCT : D I S T I N C T ;
VALUES : V A L U E S ;
RELATED : R E L A T E D ;
RELATEDTABLE : R E L A T E D T A B L E ;
USERELATIONSHIP : U S E R E L A T I O N S H I P ;
CROSSFILTER : C R O S S F I L T E R ;
SUM : S U M ;
SUMX : S U M X ;
AVERAGE : A V E R A G E ;
AVERAGEX : A V E R A G E X ;
COUNT : C O U N T ;
COUNTROWS : C O U N T R O W S ;
COUNTA : C O U N T A ;
COUNTX : C O U N T X ;
MIN : M I N ;
MAX : M A X ;
MINX : M I N X ;
MAXX : M A X X ;
IF : I F ;
SWITCH : S W I T C H ;
BLANK : B L A N K ;
ISBLANK : I S B L A N K ;

// Tokens
INTEGER : [0-9]+ ;
DECIMAL : [0-9]+ '.' [0-9]+ ;
STRING : '"' (~["\r\n] | '""')* '"' | '\'' (~['\r\n] | '\'\'')* '\'' ;
IDENTIFIER : [a-zA-Z_] [a-zA-Z0-9_]* ;

// Whitespace and comments
WS : [ \t\r\n]+ -> skip ;
LINE_COMMENT : '//' ~[\r\n]* -> skip ;
BLOCK_COMMENT : '/*' .*? '*/' -> skip ;

// Case-insensitive character fragments
fragment A : [aA] ;
fragment B : [bB] ;
fragment C : [cC] ;
fragment D : [dD] ;
fragment E : [eE] ;
fragment F : [fF] ;
fragment G : [gG] ;
fragment H : [hH] ;
fragment I : [iI] ;
fragment J : [jJ] ;
fragment K : [kK] ;
fragment L : [lL] ;
fragment M : [mM] ;
fragment N : [nN] ;
fragment O : [oO] ;
fragment P : [pP] ;
fragment Q : [qQ] ;
fragment R : [rR] ;
fragment S : [sS] ;
fragment T : [tT] ;
fragment U : [uU] ;
fragment V : [vV] ;
fragment W : [wW] ;
fragment X : [xX] ;
fragment Y : [yY] ;
fragment Z : [zZ] ;