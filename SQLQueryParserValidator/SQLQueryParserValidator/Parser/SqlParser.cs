using System;
using System.Collections.Generic;
using SQLQueryParserValidator.Lexer;
using SQLQueryParserValidator.Models;

namespace SQLQueryParserValidator.Parser
{
    // Thrown at the first syntax error. Carries the offending token so the
    // error can be reported with line and column.
    public class SyntaxException : Exception
    {
        public Token Token { get; private set; }

        public SyntaxException(string message, Token token) : base(message)
        {
            Token = token;
        }
    }

    // Phase 2: Syntax Analysis.
    // A Recursive Descent Parser: there is one method for each grammar rule,
    // and the methods call each other in the same shape as the grammar.
    //
    // Supported grammar (square brackets = optional part):
    //   SELECT [DISTINCT] select_list FROM table_name [AS alias]
    //          [WHERE condition] [GROUP BY column_list] [HAVING condition]
    //          [ORDER BY column_name [ASC|DESC]];
    //   INSERT INTO table_name (column_list) VALUES (value_list);
    //   UPDATE table_name SET column=value [, column=value ...]
    //          [WHERE condition];
    //   DELETE FROM table_name [WHERE condition];
    //
    //   condition  -> orCondition
    //   orCondition  -> andCondition (OR andCondition)*
    //   andCondition -> notCondition (AND notCondition)*
    //   notCondition -> NOT notCondition | predicate
    //   predicate  -> '(' condition ')'
    //               | operand (comparison operand
    //               | [NOT] LIKE operand
    //               | [NOT] IN '(' value_list ')'
    //               | [NOT] BETWEEN value AND value
    //               | IS [NOT] NULL)
    // AND binds tighter than OR, so operator precedence is respected.
    public class SqlParser
    {
        private List<Token> tokens;
        private int position;

        private Token Current
        {
            get { return tokens[position]; }
        }

        public SqlStatement Parse(List<Token> tokenList)
        {
            tokens = tokenList;
            position = 0;

            SqlStatement statement;

            if (Current.IsKeyword("SELECT"))
            {
                statement = ParseSelect();
            }
            else if (Current.IsKeyword("INSERT"))
            {
                statement = ParseInsert();
            }
            else if (Current.IsKeyword("UPDATE"))
            {
                statement = ParseUpdate();
            }
            else if (Current.IsKeyword("DELETE"))
            {
                statement = ParseDelete();
            }
            else
            {
                throw Error("A query must start with SELECT, INSERT, UPDATE or DELETE, " +
                            "but found " + Describe(Current) + ".");
            }

            ExpectPunctuation(";", "at the end of the query");

            if (Current.Type != TokenType.EndOfInput)
            {
                throw Error("Unexpected " + Describe(Current) +
                            " after the end of the query. Only one query can be analyzed at a time.");
            }

            return statement;
        }

        // ----- Statement rules -----

        private SelectStatement ParseSelect()
        {
            SelectStatement statement = new SelectStatement();
            ExpectKeyword("SELECT");

            statement.Distinct = MatchKeyword("DISTINCT");
            statement.Items = ParseSelectList();

            ExpectKeyword("FROM");
            ParseTableName(statement);

            if (MatchKeyword("AS"))
            {
                Token aliasToken = ExpectIdentifier("a table alias after AS");
                statement.TableAlias = aliasToken.Lexeme;
            }

            if (MatchKeyword("WHERE"))
            {
                statement.Where = ParseCondition();
            }

            if (MatchKeyword("GROUP"))
            {
                ExpectKeyword("BY");
                statement.GroupBy = ParseColumnList();
            }

            if (MatchKeyword("HAVING"))
            {
                statement.Having = ParseCondition();
            }

            if (MatchKeyword("ORDER"))
            {
                ExpectKeyword("BY");
                statement.OrderBy = ParseColumnOperand();

                if (MatchKeyword("ASC"))
                {
                    statement.OrderDirection = "ASC";
                }
                else if (MatchKeyword("DESC"))
                {
                    statement.OrderDirection = "DESC";
                }
            }

            return statement;
        }

        private InsertStatement ParseInsert()
        {
            InsertStatement statement = new InsertStatement();
            ExpectKeyword("INSERT");
            ExpectKeyword("INTO");
            ParseTableName(statement);

            ExpectPunctuation("(", "before the column list");
            statement.Columns = ParseColumnList();
            ExpectPunctuation(")", "after the column list");

            ExpectKeyword("VALUES");

            ExpectPunctuation("(", "before the value list");
            statement.Values = ParseValueList();
            ExpectPunctuation(")", "after the value list");

            return statement;
        }

        private UpdateStatement ParseUpdate()
        {
            UpdateStatement statement = new UpdateStatement();
            ExpectKeyword("UPDATE");
            ParseTableName(statement);
            ExpectKeyword("SET");

            statement.Assignments.Add(ParseAssignment());
            while (MatchPunctuation(","))
            {
                statement.Assignments.Add(ParseAssignment());
            }

            if (MatchKeyword("WHERE"))
            {
                statement.Where = ParseCondition();
            }

            return statement;
        }

        private DeleteStatement ParseDelete()
        {
            DeleteStatement statement = new DeleteStatement();
            ExpectKeyword("DELETE");
            ExpectKeyword("FROM");
            ParseTableName(statement);

            if (MatchKeyword("WHERE"))
            {
                statement.Where = ParseCondition();
            }

            return statement;
        }

        private Assignment ParseAssignment()
        {
            ColumnOperand column = ParseColumnOperand();

            if (!(Current.Type == TokenType.Operator && Current.Lexeme == "="))
            {
                throw Error("Expected '=' after column '" + column.ToDisplay() +
                            "' in the SET clause, but found " + Describe(Current) + ".");
            }

            Advance();
            LiteralOperand value = ParseLiteralValue("a value after '='");
            return new Assignment(column, value);
        }

        private void ParseTableName(SqlStatement statement)
        {
            Token tableToken = ExpectIdentifier("a table name");
            statement.TableName = tableToken.Lexeme;
            statement.TableToken = tableToken;
        }

        // ----- Lists -----

        private List<SelectItem> ParseSelectList()
        {
            List<SelectItem> items = new List<SelectItem>();

            if (MatchPunctuation("*"))
            {
                items.Add(new SelectItem(true, null));
                if (Current.IsPunctuation(","))
                {
                    throw Error("'*' cannot be combined with other columns in the SELECT list.");
                }

                return items;
            }

            items.Add(new SelectItem(false, ParseSelectOperand()));
            while (MatchPunctuation(","))
            {
                items.Add(new SelectItem(false, ParseSelectOperand()));
            }

            return items;
        }

        private Operand ParseSelectOperand()
        {
            if (IsAggregateStart())
            {
                return ParseAggregate();
            }

            return ParseColumnOperand();
        }

        private List<ColumnOperand> ParseColumnList()
        {
            List<ColumnOperand> columns = new List<ColumnOperand>();
            columns.Add(ParseColumnOperand());
            while (MatchPunctuation(","))
            {
                columns.Add(ParseColumnOperand());
            }

            return columns;
        }

        private List<LiteralOperand> ParseValueList()
        {
            List<LiteralOperand> values = new List<LiteralOperand>();
            values.Add(ParseLiteralValue("a value"));
            while (MatchPunctuation(","))
            {
                values.Add(ParseLiteralValue("a value after ','"));
            }

            return values;
        }

        // ----- Condition rules -----

        private Condition ParseCondition()
        {
            return ParseOrCondition();
        }

        private Condition ParseOrCondition()
        {
            Condition left = ParseAndCondition();
            while (MatchKeyword("OR"))
            {
                Condition right = ParseAndCondition();
                left = new BinaryCondition(left, "OR", right);
            }

            return left;
        }

        private Condition ParseAndCondition()
        {
            Condition left = ParseNotCondition();
            while (MatchKeyword("AND"))
            {
                Condition right = ParseNotCondition();
                left = new BinaryCondition(left, "AND", right);
            }

            return left;
        }

        private Condition ParseNotCondition()
        {
            if (MatchKeyword("NOT"))
            {
                return new NotCondition(ParseNotCondition());
            }

            return ParsePredicate();
        }

        private Condition ParsePredicate()
        {
            if (MatchPunctuation("("))
            {
                Condition inner = ParseCondition();
                ExpectPunctuation(")", "to close the grouped condition");
                return inner;
            }

            Operand left = ParseOperand();

            if (MatchKeyword("IS"))
            {
                bool isNegated = MatchKeyword("NOT");
                ExpectKeyword("NULL");
                return new IsNullCondition(left, isNegated);
            }

            bool negated = false;
            if (Current.IsKeyword("NOT"))
            {
                Advance();
                negated = true;
                if (!Current.IsKeyword("LIKE") && !Current.IsKeyword("IN") &&
                    !Current.IsKeyword("BETWEEN"))
                {
                    throw Error("Expected LIKE, IN or BETWEEN after NOT, but found " +
                                Describe(Current) + ".");
                }
            }

            if (MatchKeyword("LIKE"))
            {
                Operand pattern = ParseOperand();
                return new LikeCondition(left, negated, pattern);
            }

            if (MatchKeyword("IN"))
            {
                ExpectPunctuation("(", "before the IN value list");
                if (Current.IsKeyword("SELECT"))
                {
                    throw Error("Subqueries are outside the project grammar. " +
                                "IN expects a list of literal values.");
                }

                List<LiteralOperand> values = ParseValueList();
                ExpectPunctuation(")", "after the IN value list");
                return new InCondition(left, negated, values);
            }

            if (MatchKeyword("BETWEEN"))
            {
                LiteralOperand lower = ParseLiteralValue("the lower bound of BETWEEN");
                ExpectKeyword("AND");
                LiteralOperand upper = ParseLiteralValue("the upper bound of BETWEEN");
                return new BetweenCondition(left, negated, lower, upper);
            }

            if (negated)
            {
                throw Error("Expected LIKE, IN or BETWEEN after NOT, but found " +
                            Describe(Current) + ".");
            }

            if (Current.Type == TokenType.Operator && IsComparisonOperator(Current.Lexeme))
            {
                Token operatorToken = Advance();
                Operand right = ParseOperand();
                return new ComparisonCondition(left, operatorToken.Lexeme, right, operatorToken);
            }

            throw Error("Expected a comparison operator (=, !=, <>, <, >, <=, >=), " +
                        "LIKE, IN, BETWEEN or IS after '" + left.ToDisplay() +
                        "', but found " + Describe(Current) + ".");
        }

        private bool IsComparisonOperator(string op)
        {
            return op == "=" || op == "!=" || op == "<>" ||
                   op == "<" || op == ">" || op == "<=" || op == ">=";
        }

        // ----- Operand rules -----

        private Operand ParseOperand()
        {
            if (IsAggregateStart())
            {
                return ParseAggregate();
            }

            if (Current.Type == TokenType.Identifier)
            {
                return ParseColumnOperand();
            }

            if (Current.Type == TokenType.NumberLiteral ||
                Current.Type == TokenType.StringLiteral ||
                Current.IsKeyword("NULL") ||
                (Current.Type == TokenType.Operator && Current.Lexeme == "-"))
            {
                return ParseLiteralValue("a value");
            }

            throw Error("Expected a column name or a literal value, but found " +
                        Describe(Current) + ".");
        }

        private bool IsAggregateStart()
        {
            return Current.IsKeyword("COUNT") || Current.IsKeyword("SUM") ||
                   Current.IsKeyword("AVG") || Current.IsKeyword("MIN") ||
                   Current.IsKeyword("MAX");
        }

        private AggregateOperand ParseAggregate()
        {
            Token functionToken = Advance();
            string functionName = functionToken.Lexeme.ToUpperInvariant();

            ExpectPunctuation("(", "after the aggregate function " + functionName);

            AggregateOperand aggregate;
            if (MatchPunctuation("*"))
            {
                aggregate = new AggregateOperand(functionName, null, true, functionToken);
            }
            else
            {
                ColumnOperand argument = ParseColumnOperand();
                aggregate = new AggregateOperand(functionName, argument, false, functionToken);
            }

            ExpectPunctuation(")", "after the aggregate function argument");
            return aggregate;
        }

        private ColumnOperand ParseColumnOperand()
        {
            Token first = ExpectIdentifier("a column name");

            if (MatchPunctuation("."))
            {
                Token columnToken = ExpectIdentifier("a column name after '.'");
                return new ColumnOperand(first.Lexeme, columnToken.Lexeme, columnToken);
            }

            return new ColumnOperand(null, first.Lexeme, first);
        }

        private LiteralOperand ParseLiteralValue(string expected)
        {
            // Negative numbers, for example -5
            if (Current.Type == TokenType.Operator && Current.Lexeme == "-")
            {
                Token minusToken = Advance();
                if (Current.Type != TokenType.NumberLiteral)
                {
                    throw Error("Expected a number after '-', but found " +
                                Describe(Current) + ".");
                }

                Token numberToken = Advance();
                return new LiteralOperand(LiteralKind.Number,
                    "-" + numberToken.Lexeme, minusToken);
            }

            if (Current.Type == TokenType.NumberLiteral)
            {
                Token token = Advance();
                return new LiteralOperand(LiteralKind.Number, token.Lexeme, token);
            }

            if (Current.Type == TokenType.StringLiteral)
            {
                Token token = Advance();
                return new LiteralOperand(LiteralKind.String, token.Value, token);
            }

            if (Current.IsKeyword("NULL"))
            {
                Token token = Advance();
                return new LiteralOperand(LiteralKind.Null, "NULL", token);
            }

            throw Error("Expected " + expected +
                        " (a number, a string in single quotes, or NULL), but found " +
                        Describe(Current) + ".");
        }

        // ----- Token helpers -----

        private Token Advance()
        {
            Token token = Current;
            if (position < tokens.Count - 1)
            {
                position++;
            }

            return token;
        }

        private bool MatchKeyword(string keyword)
        {
            if (Current.IsKeyword(keyword))
            {
                Advance();
                return true;
            }

            return false;
        }

        private bool MatchPunctuation(string symbol)
        {
            if (Current.IsPunctuation(symbol))
            {
                Advance();
                return true;
            }

            return false;
        }

        private void ExpectKeyword(string keyword)
        {
            if (!MatchKeyword(keyword))
            {
                throw Error("Expected keyword " + keyword + ", but found " +
                            Describe(Current) + ".");
            }
        }

        private void ExpectPunctuation(string symbol, string where)
        {
            if (!MatchPunctuation(symbol))
            {
                throw Error("Expected '" + symbol + "' " + where + ", but found " +
                            Describe(Current) + ".");
            }
        }

        private Token ExpectIdentifier(string expected)
        {
            if (Current.Type == TokenType.Identifier)
            {
                return Advance();
            }

            throw Error("Expected " + expected + ", but found " + Describe(Current) + ".");
        }

        private string Describe(Token token)
        {
            if (token.Type == TokenType.EndOfInput)
            {
                return "the end of the query";
            }

            if (token.Type == TokenType.Keyword &&
                SqlLexer.IsUnsupportedKeyword(token.Lexeme))
            {
                return "'" + token.Lexeme.ToUpperInvariant() +
                       "', which is outside the project grammar";
            }

            return "'" + token.Lexeme + "'";
        }

        private SyntaxException Error(string message)
        {
            return new SyntaxException(message, Current);
        }
    }
}
