namespace SQLQueryParserValidator.Models
{
    // One error found during any compiler phase.
    // Category is "Lexical", "Syntax" or "Semantic".
    public class AnalysisError
    {
        public string Category { get; private set; }
        public string Message { get; private set; }
        public int Line { get; private set; }
        public int Column { get; private set; }

        public AnalysisError(string category, string message, int line, int column)
        {
            Category = category;
            Message = message;
            Line = line;
            Column = column;
        }

        public override string ToString()
        {
            if (Line > 0)
            {
                return "[" + Category + " Error] Line " + Line + ", Column " + Column + ": " + Message;
            }

            return "[" + Category + " Error] " + Message;
        }
    }
}
