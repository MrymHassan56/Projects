using System;
using System.Collections.Generic;
using SQLQueryParserValidator.Models;

namespace SQLQueryParserValidator.Lexer
{
    // Result of lexical analysis: the tokens plus any lexical errors.
    public class LexerResult
    {
        public List<Token> Tokens { get; private set; }
        public List<AnalysisError> Errors { get; private set; }

        public LexerResult(List<Token> tokens, List<AnalysisError> errors)
        {
            Tokens = tokens;
            Errors = errors;
        }
    }

    // Phase 1: Lexical Analysis.
    // Groups the characters of the query into tokens (keywords, identifiers,
    // operators, numeric/string literals and punctuation) and reports
    // invalid characters or malformed literals with line and column.
    public class SqlLexer
    {
        // Keywords supported by the project grammar.
        private static readonly HashSet<string> Keywords =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "SELECT", "DISTINCT", "FROM", "AS", "WHERE", "GROUP", "BY",
                "HAVING", "ORDER", "ASC", "DESC",
                "INSERT", "INTO", "VALUES",
                "UPDATE", "SET",
                "DELETE",
                "AND", "OR", "NOT", "LIKE", "IN", "BETWEEN", "IS", "NULL",
                "COUNT", "SUM", "AVG", "MIN", "MAX"
            };

        // Real SQL keywords that are outside the project grammar. They are
        // still recognized as keywords so the parser can give a clear
        // "outside the project grammar" message instead of a confusing one.
        private static readonly HashSet<string> UnsupportedKeywords =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "JOIN", "INNER", "LEFT", "RIGHT", "FULL", "OUTER", "CROSS", "ON",
                "UNION", "INTERSECT", "EXCEPT",
                "CREATE", "DROP", "ALTER", "TABLE", "PRIMARY", "KEY",
                "FOREIGN", "REFERENCES", "CONSTRAINT", "INDEX", "VIEW",
                "TRIGGER", "PROCEDURE", "EXEC", "EXECUTE", "GRANT", "REVOKE",
                "TRUNCATE", "CASE", "WHEN", "THEN", "ELSE", "END",
                "EXISTS", "ALL", "ANY", "TOP", "LIMIT", "OFFSET"
            };

        public static bool IsUnsupportedKeyword(string word)
        {
            return UnsupportedKeywords.Contains(word);
        }

        private string input;
        private int position;
        private int line;
        private int column;
        private List<Token> tokens;
        private List<AnalysisError> errors;

        public LexerResult Tokenize(string query)
        {
            input = query ?? string.Empty;
            position = 0;
            line = 1;
            column = 1;
            tokens = new List<Token>();
            errors = new List<AnalysisError>();

            while (position < input.Length)
            {
                char current = input[position];

                if (current == ' ' || current == '\t' || current == '\r')
                {
                    Advance();
                }
                else if (current == '\n')
                {
                    position++;
                    line++;
                    column = 1;
                }
                else if (char.IsLetter(current) || current == '_')
                {
                    ReadWord();
                }
                else if (char.IsDigit(current))
                {
                    ReadNumber();
                }
                else if (current == '\'')
                {
                    ReadString();
                }
                else if (IsOperatorStart(current))
                {
                    ReadOperator();
                }
                else if (current == ',' || current == '(' || current == ')' ||
                         current == ';' || current == '*' || current == '.')
                {
                    tokens.Add(new Token(TokenType.Punctuation, current.ToString(),
                        current.ToString(), line, column));
                    Advance();
                }
                else
                {
                    errors.Add(new AnalysisError("Lexical",
                        "Invalid character '" + current + "' is not part of the SQL grammar.",
                        line, column));
                    Advance();
                }
            }

            tokens.Add(new Token(TokenType.EndOfInput, "<EOF>", string.Empty, line, column));
            return new LexerResult(tokens, errors);
        }

        private char Advance()
        {
            char current = input[position];
            position++;
            column++;
            return current;
        }

        private char Peek()
        {
            if (position >= input.Length)
            {
                return '\0';
            }

            return input[position];
        }

        private void ReadWord()
        {
            int startLine = line;
            int startColumn = column;
            int start = position;

            while (position < input.Length &&
                   (char.IsLetterOrDigit(input[position]) || input[position] == '_'))
            {
                Advance();
            }

            string word = input.Substring(start, position - start);
            TokenType type = (Keywords.Contains(word) || UnsupportedKeywords.Contains(word))
                ? TokenType.Keyword
                : TokenType.Identifier;

            tokens.Add(new Token(type, word, word, startLine, startColumn));
        }

        private void ReadNumber()
        {
            int startLine = line;
            int startColumn = column;
            int start = position;

            while (position < input.Length && char.IsDigit(input[position]))
            {
                Advance();
            }

            // Optional decimal part, for example 3.5
            if (Peek() == '.')
            {
                Advance();
                if (position >= input.Length || !char.IsDigit(input[position]))
                {
                    errors.Add(new AnalysisError("Lexical",
                        "Malformed numeric literal '" + input.Substring(start, position - start) +
                        "'. A digit is expected after the decimal point.",
                        startLine, startColumn));
                }
                else
                {
                    while (position < input.Length && char.IsDigit(input[position]))
                    {
                        Advance();
                    }
                }
            }

            // A letter directly after a number, for example 20abc, is malformed.
            if (position < input.Length &&
                (char.IsLetter(input[position]) || input[position] == '_'))
            {
                while (position < input.Length &&
                       (char.IsLetterOrDigit(input[position]) || input[position] == '_'))
                {
                    Advance();
                }

                errors.Add(new AnalysisError("Lexical",
                    "Malformed numeric literal '" + input.Substring(start, position - start) + "'.",
                    startLine, startColumn));
            }

            string number = input.Substring(start, position - start);
            tokens.Add(new Token(TokenType.NumberLiteral, number, number, startLine, startColumn));
        }

        private void ReadString()
        {
            int startLine = line;
            int startColumn = column;
            int start = position;

            Advance(); // opening quote
            string value = string.Empty;
            bool closed = false;

            while (position < input.Length)
            {
                char current = input[position];

                if (current == '\'')
                {
                    // Two single quotes inside a string mean one quote character.
                    if (position + 1 < input.Length && input[position + 1] == '\'')
                    {
                        value += '\'';
                        Advance();
                        Advance();
                    }
                    else
                    {
                        Advance(); // closing quote
                        closed = true;
                        break;
                    }
                }
                else if (current == '\n')
                {
                    break;
                }
                else
                {
                    value += current;
                    Advance();
                }
            }

            if (!closed)
            {
                errors.Add(new AnalysisError("Lexical",
                    "Unterminated string literal. A closing single quote (') is missing.",
                    startLine, startColumn));
            }

            string lexeme = input.Substring(start, position - start);
            tokens.Add(new Token(TokenType.StringLiteral, lexeme, value, startLine, startColumn));
        }

        private bool IsOperatorStart(char current)
        {
            return current == '=' || current == '<' || current == '>' ||
                   current == '!' || current == '-' || current == '+' ||
                   current == '/' || current == '%';
        }

        private void ReadOperator()
        {
            int startLine = line;
            int startColumn = column;
            char current = Advance();
            string op = current.ToString();

            // Two-character operators: !=, <>, <=, >=
            if ((current == '!' || current == '<' || current == '>') && Peek() == '=')
            {
                op += Advance();
            }
            else if (current == '<' && Peek() == '>')
            {
                op += Advance();
            }
            else if (current == '!')
            {
                errors.Add(new AnalysisError("Lexical",
                    "Invalid operator '!'. Did you mean '!='?",
                    startLine, startColumn));
            }

            tokens.Add(new Token(TokenType.Operator, op, op, startLine, startColumn));
        }
    }
}
