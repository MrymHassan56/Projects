namespace SQLQueryParserValidator.Lexer
{
    // The categories a token can belong to after lexical analysis.
    public enum TokenType
    {
        Keyword,
        Identifier,
        NumberLiteral,
        StringLiteral,
        Operator,
        Punctuation,
        EndOfInput
    }

    // One token produced by the lexical analyzer.
    // Lexeme is the exact text written by the user, Value is the cleaned
    // value (for a string literal the surrounding quotes are removed).
    public class Token
    {
        public TokenType Type { get; private set; }
        public string Lexeme { get; private set; }
        public string Value { get; private set; }
        public int Line { get; private set; }
        public int Column { get; private set; }

        public Token(TokenType type, string lexeme, string value, int line, int column)
        {
            Type = type;
            Lexeme = lexeme;
            Value = value;
            Line = line;
            Column = column;
        }

        public bool IsKeyword(string keyword)
        {
            return Type == TokenType.Keyword &&
                   string.Equals(Lexeme, keyword, System.StringComparison.OrdinalIgnoreCase);
        }

        public bool IsPunctuation(string symbol)
        {
            return Type == TokenType.Punctuation && Lexeme == symbol;
        }

        public override string ToString()
        {
            return Type + " : " + Lexeme + "  (Line " + Line + ", Column " + Column + ")";
        }
    }
}
