# SQL Query Parser and Validator

Compiler Construction semester project — C# Windows Forms desktop application
(Visual Studio Community, .NET 8 Windows Forms).

Developed by: Maryam Hassan Zahid
Course: Compiler Construction

The application analyzes a user-entered SQL query through compiler
construction phases and reports whether it is **Valid** or **Invalid**.
It validates queries only; it does not connect to or execute anything on a
live database.

## How to run

1. Clone or download this repository.
2. Open `SQLQueryParserValidator.sln` in Visual Studio Community.
3. Press **F5** (or the green Start button) to build and run.
4. Type a query and click **Analyze Query**. Use **Clear / Reset** to clear
   the query and all results.

If Visual Studio asks to install the .NET 8 targeting pack / SDK, allow it,
or right-click the project > Properties and retarget to the .NET version
installed on your computer.

## Compiler phases shown in the application

All 7 phases of the project execute **one by one, in order**, on every
analysis. Each phase box first shows **Executing** (yellow), then the
phase's own output appears in its own table/panel and the box turns **Passed** (green)
or **Failed** (red). If a phase fails, execution stops right there: every following work phase
(up to Phase 6) is **Skipped** (grey), does not run at all and its output is not generated.
Phase 7 (Validation / Error Reporting) always runs last, because its job is to generate the
list of errors found; the final **Invalid** result is shown on the badge and the error list
with error type, line and column appears in the Phase 7 panel. If every phase passes, the final
result is **Valid** with the complete output of all 7 phases:

1. **Lexical Analysis** — tokens (keywords, identifiers, operators,
   numeric/string literals, punctuation) with line and column, shown in
   the Tokens panel with color coding by token type.
2. **Syntax Analysis** — a Recursive Descent Parser checks the token
   sequence against the grammar below, and the **Parse Tree** it creates
   is shown in the Phase 2 output panel.
3. **AST Generation** — an Abstract Syntax Tree of the statement, columns,
   table, conditions, grouping, sorting and aggregate expressions,
   shown in the AST panel.
4. **Semantic Analysis** — table/column references, value types and basic
   grouping/aggregate rules are checked against the predefined schema,
   with a check-by-check report in the Phase 4 output panel.
5. **Symbol Table** — the predefined schema stored in C# dictionaries,
   shown in the Symbol Table panel with the tables/columns referenced by
   the query highlighted.
6. **IR Generation** — a readable intermediate representation summary for
   successfully analyzed queries, shown in the IR panel.
7. **Validation / Error Reporting** — every error is identified by type
   (**Lexical**, **Syntax** or **Semantic**), each type in its own color,
   with line/column where possible and a summary count per type in the
   Errors panel, plus a final Valid/Invalid status. A query is Valid only
   if all checks pass.

## Supported grammar

Square brackets indicate optional parts. The semicolon at the end is part
of the grammar.

```
SELECT [DISTINCT] select_list FROM table_name [AS alias]
       [WHERE condition] [GROUP BY column_list] [HAVING condition]
       [ORDER BY column_name [ASC|DESC]];

INSERT INTO table_name (column_list) VALUES (value_list);

UPDATE table_name SET column=value [, column=value ...] [WHERE condition];

DELETE FROM table_name [WHERE condition];
```

- Aggregate functions: `COUNT`, `SUM`, `AVG`, `MIN`, `MAX`
  (for example `COUNT(id)`, `COUNT(*)`).
- Condition operators: `=  !=  <>  <  >  <=  >=`, `AND`, `OR`, `NOT`,
  `LIKE`, `IN`, `BETWEEN`, `IS NULL`, `IS NOT NULL`, and parentheses for
  grouping. `AND` has higher precedence than `OR`.
- Identifiers, string literals in single quotes, numeric literals
  (including negative and decimal numbers), commas, `*`, parentheses and
  the semicolon are recognized.
- A column may be qualified with the table name or its alias,
  for example `s.age` after `FROM Students AS s`.

Outside the project grammar (rejected with an error): JOINs, subqueries,
set operations (UNION etc.), stored procedures and database-specific
extensions.

## Window layout

The SQL Query box is on the left with Analyze Query, Clear / Reset and the
Valid/Invalid badge below it. The Compiler Phases Execution boxes are on
the right. Below, every phase has its own always-visible output table/panel
(Phase 1 lexemes/tokens, Phase 2 parse tree, Phase 3 AST, Phase 4 semantic
report, Phase 5 symbol table, Phase 6 IR, Phase 7 validation/errors), so
no phase output disappears when the next phase runs. If a phase fails,
nothing is created for the following phases and the final Invalid result
is shown right there.

## Predefined schema

| Table    | Columns (type)                                  |
|----------|-------------------------------------------------|
| Students | id (numeric), name (string), age (numeric)      |
| Teachers | id (numeric), name (string), subject (string)   |
| Courses  | id (numeric), title (string), credits (numeric) |

## Project structure

```
SQLQueryParserValidator.sln
SQLQueryParserValidator/
  Program.cs                     Application entry point
  Form1.cs / Form1.Designer.cs   Windows Forms interface
  Lexer/Token.cs                 Token and token types
  Lexer/SqlLexer.cs              Lexical analyzer
  Parser/SqlParser.cs            Recursive Descent Parser
  Parser/ParseTreeBuilder.cs     Parse tree generation (Phase 2 output)
  Models/QueryModel.cs           Parsed statement / condition classes
  Models/AnalysisError.cs        Categorized error class
  AST/AstNode.cs                 AST node
  AST/AstBuilder.cs              AST generation
  Semantic/SymbolTable.cs        Predefined schema (symbol table)
  Semantic/SemanticAnalyzer.cs   Semantic validation
  IntermediateRepresentation/IrGenerator.cs   IR generation
  Analysis/QueryAnalyzer.cs      Runs all phases in order
```

## Sample test queries

### Valid queries

```sql
SELECT name, age FROM Students WHERE age >= 18 ORDER BY age DESC;
SELECT subject, COUNT(id) FROM Teachers GROUP BY subject HAVING COUNT(id) > 1;
INSERT INTO Students (id, name, age) VALUES (1, 'Ali', 20);
UPDATE Students SET age = 21, name = 'Ali' WHERE id = 1;
DELETE FROM Students WHERE age BETWEEN 10 AND 15;
SELECT DISTINCT title FROM Courses WHERE credits >= 3 AND title LIKE 'C%';
SELECT * FROM Students AS s WHERE s.age IN (18, 19, 20) OR s.name IS NOT NULL;
```

### Invalid queries (expected error category)

```sql
-- Lexical error: invalid character @
SELECT name FROM Students WHERE age >= 18@;

-- Lexical error: unterminated string literal
SELECT name FROM Students WHERE name = 'Ali;

-- Syntax error: FROM is missing
SELECT name Students;

-- Syntax error: JOIN is outside the project grammar
SELECT name FROM Students JOIN Teachers ON Students.id = Teachers.id;

-- Semantic error: column salary does not exist in Students
SELECT salary FROM Students;

-- Semantic error: table Employees does not exist in the schema
SELECT name FROM Employees;

-- Semantic error: numeric column compared with a string value
SELECT name FROM Students WHERE age = 'Ali';

-- Semantic error: 2 columns but only 1 value
INSERT INTO Students (id, name) VALUES (1);

-- Semantic error: aggregate mixed with a plain column, no GROUP BY
SELECT name, COUNT(id) FROM Students;

-- Semantic error: SUM can only be used with a numeric column
SELECT SUM(name) FROM Students;
```
