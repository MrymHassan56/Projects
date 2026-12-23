using System;
using System.Text;
using System.Collections.Generic;
using SQLQueryParserValidator.AST;
using SQLQueryParserValidator.IntermediateRepresentation;
using SQLQueryParserValidator.Lexer;
using SQLQueryParserValidator.Models;
using SQLQueryParserValidator.Parser;
using SQLQueryParserValidator.Semantic;

namespace SQLQueryParserValidator.Analysis
{
    public enum PhaseStatus
    {
        Ready,
        Passed,
        Failed,
        Skipped
    }

    // Execution result of one compiler phase, shown in the phase pipeline
    // at the top of the main window.
    public class PhaseResult
    {
        public int Number { get; private set; }
        public string Name { get; private set; }
        public PhaseStatus Status { get; set; }
        public string Detail { get; set; }

        public PhaseResult(int number, string name)
        {
            Number = number;
            Name = name;
            Status = PhaseStatus.Ready;
            Detail = "Ready";
        }
    }

    // One row of the Symbol Table tab.
    public class SymbolTableEntry
    {
        public string TableName { get; set; }
        public string ColumnName { get; set; }
        public string DataType { get; set; }
        public string Status { get; set; }
    }

    // Everything one analysis run produces, for display in the interface.
    public class AnalysisResult
    {
        public List<Token> Tokens { get; set; }
        public List<AnalysisError> Errors { get; set; }
        public SqlStatement Statement { get; set; }
        public AstNode ParseTree { get; set; }
        public AstNode Ast { get; set; }
        public string SemanticReport { get; set; }
        public string Ir { get; set; }
        public List<PhaseResult> Phases { get; set; }
        public List<SymbolTableEntry> SymbolEntries { get; set; }

        public bool IsValid
        {
            get { return Errors != null && Errors.Count == 0; }
        }

        public AnalysisResult()
        {
            Tokens = new List<Token>();
            Errors = new List<AnalysisError>();
            Ir = string.Empty;
            SemanticReport = string.Empty;
            SymbolEntries = new List<SymbolTableEntry>();

            // The 7 phases of the project proposal, in execution order.
            Phases = new List<PhaseResult>
            {
                new PhaseResult(1, "Lexical Analysis"),
                new PhaseResult(2, "Syntax Analysis"),
                new PhaseResult(3, "AST Generation"),
                new PhaseResult(4, "Semantic Analysis"),
                new PhaseResult(5, "Symbol Table"),
                new PhaseResult(6, "IR Generation"),
                new PhaseResult(7, "Validation")
            };
        }

        public PhaseResult Phase(int number)
        {
            return Phases[number - 1];
        }
    }

    // Runs the 7 compiler phases of the proposal in order:
    //   1. Lexical Analysis     2. Syntax Analysis    3. AST Generation
    //   4. Semantic Analysis    5. Symbol Table       6. IR Generation
    //   7. Validation / Error Reporting (final Valid or Invalid)
    // Strict stop: if a phase fails, the later work phases (up to Phase 6)
    // are Skipped and nothing is generated for them. Phase 7 (Validation /
    // Error Reporting) always runs, because its job is to generate the
    // list of errors that were found and show the final Invalid result.
    // A query is Valid only if every applicable check passes.
    public class QueryAnalyzer
    {
        private readonly SymbolTable symbolTable;

        public QueryAnalyzer()
        {
            symbolTable = new SymbolTable();
        }

        public string SchemaDisplayText()
        {
            return symbolTable.SchemaDisplayText();
        }

        public AnalysisResult Analyze(string query)
        {
            AnalysisResult result = new AnalysisResult();

            if (string.IsNullOrWhiteSpace(query))
            {
                result.Errors.Add(new AnalysisError("Syntax",
                    "The query is empty. Please write a SELECT, INSERT, UPDATE or DELETE query.",
                    1, 1));
                SetPhase(result, 1, PhaseStatus.Failed, "Empty query");
                SkipPhases(result, 2, 6);
                SetPhase7Invalid(result);
                return Finish(result);
            }

            // Phase 1: Lexical Analysis
            SqlLexer lexer = new SqlLexer();
            LexerResult lexerResult = lexer.Tokenize(query);
            result.Tokens = lexerResult.Tokens;

            if (lexerResult.Errors.Count > 0)
            {
                result.Errors.AddRange(lexerResult.Errors);
                SetPhase(result, 1, PhaseStatus.Failed,
                    lexerResult.Errors.Count + " lexical error(s)");
                SkipPhases(result, 2, 6);
                SetPhase7Invalid(result);
                return Finish(result);
            }

            int tokenCount = 0;
            foreach (Token token in result.Tokens)
            {
                if (token.Type != TokenType.EndOfInput)
                {
                    tokenCount++;
                }
            }

            SetPhase(result, 1, PhaseStatus.Passed, tokenCount + " tokens found");

            // Phase 2: Syntax Analysis (Recursive Descent Parser)
            SqlParser parser = new SqlParser();
            try
            {
                result.Statement = parser.Parse(lexerResult.Tokens);
            }
            catch (SyntaxException ex)
            {
                int line = ex.Token != null ? ex.Token.Line : 0;
                int column = ex.Token != null ? ex.Token.Column : 0;
                result.Errors.Add(new AnalysisError("Syntax", ex.Message, line, column));
                SetPhase(result, 2, PhaseStatus.Failed, "1 syntax error");
                SkipPhases(result, 3, 6);
                SetPhase7Invalid(result);
                return Finish(result);
            }

            SetPhase(result, 2, PhaseStatus.Passed, "Grammar matched");
            ParseTreeBuilder parseTreeBuilder = new ParseTreeBuilder();
            result.ParseTree = parseTreeBuilder.Build(result.Statement);

            // Phase 3: AST Generation (after successful parsing)
            AstBuilder astBuilder = new AstBuilder();
            result.Ast = astBuilder.Build(result.Statement);
            SetPhase(result, 3, PhaseStatus.Passed, "AST generated");

            // Phase 4: Semantic Analysis, using Phase 5: the Symbol Table
            SemanticAnalyzer semanticAnalyzer = new SemanticAnalyzer(symbolTable);
            List<AnalysisError> semanticErrors =
                semanticAnalyzer.Analyze(result.Statement);
            result.Errors.AddRange(semanticErrors);
            result.SemanticReport = BuildSemanticReport(
                result.Statement, semanticErrors);

            if (semanticErrors.Count > 0)
            {
                // Strict stop: the query is invalid in Phase 4, so
                // Phases 5 and 6 do not run and nothing is generated
                // for them. Phase 7 still runs to list the errors.
                SetPhase(result, 4, PhaseStatus.Failed,
                    semanticErrors.Count + " semantic error(s)");
                SkipPhases(result, 5, 6);
                SetPhase7Invalid(result);
                return Finish(result);
            }

            SetPhase(result, 4, PhaseStatus.Passed, "No semantic errors");

            // Phase 5: Symbol Table
            TableSchema foundTable = symbolTable.FindTable(result.Statement.TableName);
            SetPhase(result, 5, PhaseStatus.Passed,
                "Table '" + foundTable.Name + "' found");

            // Phase 6: IR Generation, only for a fully valid query
            IrGenerator irGenerator = new IrGenerator();
            result.Ir = irGenerator.Generate(result.Statement);
            SetPhase(result, 6, PhaseStatus.Passed, "IR generated");

            // Phase 7: Validation / Error Reporting (final result)
            SetPhase(result, 7, PhaseStatus.Passed, "Valid Query");
            return Finish(result);
        }

        // Human-readable output of Phase 4, shown in the Phase 4 output panel.
        private string BuildSemanticReport(SqlStatement statement,
            List<AnalysisError> semanticErrors)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Semantic Analysis Report");
            builder.AppendLine("------------------------");

            TableSchema foundTable = symbolTable.FindTable(statement.TableName);
            if (foundTable != null)
            {
                builder.AppendLine("✓ Table check: '" + foundTable.Name +
                    "' exists in the symbol table.");
            }
            else
            {
                builder.AppendLine("✗ Table check: '" + statement.TableName +
                    "' does not exist in the symbol table.");
                builder.AppendLine("  Available tables: " +
                    symbolTable.TableNamesText() + ".");
            }

            HashSet<string> referencedColumns =
                new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            CollectReferencedColumns(statement, referencedColumns);
            if (referencedColumns.Count > 0)
            {
                List<string> names = new List<string>(referencedColumns);
                names.Sort();
                builder.AppendLine("Referenced columns: " +
                    string.Join(", ", names.ToArray()));
            }

            if (semanticErrors.Count == 0)
            {
                builder.AppendLine("✓ Column check: every referenced column exists.");
                builder.AppendLine("✓ Type check: all compared and assigned " +
                    "values have compatible types.");
                builder.AppendLine("✓ Grouping/aggregate rules: satisfied.");
                builder.AppendLine();
                builder.AppendLine("Result: Semantic analysis PASSED.");
            }
            else
            {
                builder.AppendLine();
                builder.AppendLine("Semantic errors found:");
                foreach (AnalysisError error in semanticErrors)
                {
                    builder.AppendLine("✗ " + error.Message);
                }

                builder.AppendLine();
                builder.AppendLine("Result: Semantic analysis FAILED. " +
                    "IR will not be generated.");
            }

            return builder.ToString().TrimEnd();
        }

        private void SetPhase(AnalysisResult result, int number,
            PhaseStatus status, string detail)
        {
            PhaseResult phase = result.Phase(number);
            phase.Status = status;
            phase.Detail = detail;
        }

        private void SkipPhases(AnalysisResult result, int from, int to)
        {
            for (int number = from; number <= to; number++)
            {
                SetPhase(result, number, PhaseStatus.Skipped, "Not generated");
            }
        }

        // Phase 7 always runs: it generates the error list and the
        // final Invalid validation result, even when an earlier
        // phase failed and the phases in between were skipped.
        private void SetPhase7Invalid(AnalysisResult result)
        {
            SetPhase(result, 7, PhaseStatus.Failed,
                "Invalid - " + result.Errors.Count + " error(s)");
        }

        private AnalysisResult Finish(AnalysisResult result)
        {
            result.SymbolEntries = BuildSymbolEntries(result.Statement);
            return result;
        }

        // Rows for the Phase 5 Symbol Table panel: every predefined table/column,
        // marked with whether the analyzed query referenced it.
        public List<SymbolTableEntry> BuildSymbolEntries(SqlStatement statement)
        {
            List<SymbolTableEntry> entries = new List<SymbolTableEntry>();
            HashSet<string> referencedColumns =
                new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string referencedTable = null;

            if (statement != null)
            {
                referencedTable = statement.TableName;
                CollectReferencedColumns(statement, referencedColumns);
            }

            foreach (TableSchema table in symbolTable.AllTables())
            {
                bool isReferencedTable = referencedTable != null &&
                    string.Equals(table.Name, referencedTable,
                        StringComparison.OrdinalIgnoreCase);

                foreach (ColumnSchema column in table.Columns)
                {
                    string status;
                    if (statement == null)
                    {
                        status = "Ready";
                    }
                    else if (isReferencedTable && referencedColumns.Contains(column.Name))
                    {
                        status = "Referenced in query";
                    }
                    else if (isReferencedTable)
                    {
                        status = "Table referenced";
                    }
                    else
                    {
                        status = "Not referenced";
                    }

                    entries.Add(new SymbolTableEntry
                    {
                        TableName = table.Name,
                        ColumnName = column.Name,
                        DataType = column.Type == ColumnType.Numeric
                            ? "numeric"
                            : "string",
                        Status = status
                    });
                }
            }

            // A referenced table that is not in the symbol table is shown
            // as its own row so the semantic error is easy to see.
            if (statement != null &&
                symbolTable.FindTable(statement.TableName) == null)
            {
                entries.Add(new SymbolTableEntry
                {
                    TableName = statement.TableName,
                    ColumnName = "-",
                    DataType = "-",
                    Status = "NOT FOUND in symbol table"
                });
            }

            return entries;
        }

        private void CollectReferencedColumns(SqlStatement statement,
            HashSet<string> columns)
        {
            SelectStatement select = statement as SelectStatement;
            InsertStatement insert = statement as InsertStatement;
            UpdateStatement update = statement as UpdateStatement;
            DeleteStatement delete = statement as DeleteStatement;

            if (select != null)
            {
                foreach (SelectItem item in select.Items)
                {
                    if (!item.IsStar)
                    {
                        CollectOperandColumns(item.Operand, columns);
                    }
                }

                CollectConditionColumns(select.Where, columns);
                foreach (ColumnOperand column in select.GroupBy)
                {
                    columns.Add(column.ColumnName);
                }

                CollectConditionColumns(select.Having, columns);
                if (select.OrderBy != null)
                {
                    columns.Add(select.OrderBy.ColumnName);
                }
            }
            else if (insert != null)
            {
                foreach (ColumnOperand column in insert.Columns)
                {
                    columns.Add(column.ColumnName);
                }
            }
            else if (update != null)
            {
                foreach (Assignment assignment in update.Assignments)
                {
                    columns.Add(assignment.Column.ColumnName);
                }

                CollectConditionColumns(update.Where, columns);
            }
            else if (delete != null)
            {
                CollectConditionColumns(delete.Where, columns);
            }
        }

        private void CollectConditionColumns(Condition condition,
            HashSet<string> columns)
        {
            if (condition == null)
            {
                return;
            }

            BinaryCondition binary = condition as BinaryCondition;
            NotCondition not = condition as NotCondition;
            ComparisonCondition comparison = condition as ComparisonCondition;
            LikeCondition like = condition as LikeCondition;
            InCondition inCondition = condition as InCondition;
            BetweenCondition between = condition as BetweenCondition;
            IsNullCondition isNull = condition as IsNullCondition;

            if (binary != null)
            {
                CollectConditionColumns(binary.Left, columns);
                CollectConditionColumns(binary.Right, columns);
            }
            else if (not != null)
            {
                CollectConditionColumns(not.Inner, columns);
            }
            else if (comparison != null)
            {
                CollectOperandColumns(comparison.Left, columns);
                CollectOperandColumns(comparison.Right, columns);
            }
            else if (like != null)
            {
                CollectOperandColumns(like.Left, columns);
                CollectOperandColumns(like.Pattern, columns);
            }
            else if (inCondition != null)
            {
                CollectOperandColumns(inCondition.Left, columns);
            }
            else if (between != null)
            {
                CollectOperandColumns(between.Left, columns);
            }
            else if (isNull != null)
            {
                CollectOperandColumns(isNull.Left, columns);
            }
        }

        private void CollectOperandColumns(Operand operand, HashSet<string> columns)
        {
            ColumnOperand column = operand as ColumnOperand;
            AggregateOperand aggregate = operand as AggregateOperand;

            if (column != null)
            {
                columns.Add(column.ColumnName);
            }
            else if (aggregate != null && aggregate.Argument != null)
            {
                columns.Add(aggregate.Argument.ColumnName);
            }
        }
    }
}
