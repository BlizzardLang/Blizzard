grammar blizzard;

//////////////////////////////////////////////////////////////////////////////////////////
// Parser Rules
//////////////////////////////////////////////////////////////////////////////////////////

program: statement* EOF;
statement
    : ((expression | variableDeclaration) SEMI)
    | functionDefinition
    ;

expression
    : literal                           #literalExpression
    | functionCall                      #functionCallExpression
    | '(' expression ')'                #parenthesesExpression
    | expression MUL_DIV expression     #MulDivExpression
    | expression ADD_SUB expression     #AddSubExpression
    | IDENTIFIER                        #identifierExpression
    ;

literal: STRING | INTEGER | DECIMAL;
type: TYPE_NAME | IDENTIFIER;
variableDeclaration: type IDENTIFIER '=' expression;
functionDefinition
    : VOID IDENTIFIER '(' (parameter_declaration (',' parameter_declaration)*)? ')' '{' statement* return_void_statement? '}'   #voidFunctionDefinition
    | type IDENTIFIER '(' (parameter_declaration (',' parameter_declaration)*)? ')' '{' statement* return_statement '}'         #typeFunctionDefinition
    ;
functionCall: IDENTIFIER '(' (expression (',' expression)*)? ')';

parameter_declaration: type IDENTIFIER;
return_statement: RET (IDENTIFIER | literal | expression) SEMI;
return_void_statement: RET functionCall? SEMI;



//////////////////////////////////////////////////////////////////////////////////////////
// Lexer Rules
//////////////////////////////////////////////////////////////////////////////////////////

SEMI: ';';

VOID: 'void';
RET: 'ret';

TYPE_NAME: 'str' | 'int' | 'dec';           // The valid type literal names
STRING: '"' ~'"'* '"';                      // Matches a string literal
INTEGER: '-'? [0-9]+;                       // Matches an integer literal
DECIMAL: '-'? [0-9]* '.' [0-9]+;            // Matches a decimal literal

IDENTIFIER: [a-zA-Z_][a-zA-Z0-9_]*;         // Name identifier for variables and functions
MUL_DIV: '*' | '/';                         // The multiplication and division operators
ADD_SUB: '+' | '-';                         // The addition and subtraction operators



/*
 * Ignore comments and irrelevant whitespace
 */
SINGLE_LINE_COMMENT: '//' .*? ('\r'? '\n') -> skip;
MULTI_LINE_COMMENT: '/*' .*? '*/' -> skip;
WHITESPACE: [ \t\r\n] -> skip;
