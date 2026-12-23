using System.Collections.Generic;
using SQLQueryParserValidator.Lexer;

namespace SQLQueryParserValidator.Models
{
    // The classes in this file are the structured form of a parsed query.
    // The parser builds them, and the AST, semantic analyzer and IR
    // generator all work on them.

    public enum LiteralKind
    {
        Number,
        String,
        Null
    }

    // ----- Operands (the values used inside conditions and select lists) -----

    public abstract class Operand
    {
        public Token Token { get; protected set; }
        public abstract string ToDisplay();
    }

    // A column reference, optionally qualified: name  or  s.name
    public class ColumnOperand : Operand
    {
        public string Qualifier { get; private set; }
        public string ColumnName { get; private set; }

        public ColumnOperand(string qualifier, string columnName, Token token)
        {
            Qualifier = qualifier;
            ColumnName = columnName;
            Token = token;
        }

        public override string ToDisplay()
        {
            if (string.IsNullOrEmpty(Qualifier))
            {
                return ColumnName;
            }

            return Qualifier + "." + ColumnName;
        }
    }

    // A literal value written in the query: 20, 3.5, 'Ali' or NULL.
    public class LiteralOperand : Operand
    {
        public LiteralKind Kind { get; private set; }
        public string Value { get; private set; }

        public LiteralOperand(LiteralKind kind, string value, Token token)
        {
            Kind = kind;
            Value = value;
            Token = token;
        }

        public override string ToDisplay()
        {
            if (Kind == LiteralKind.String)
            {
                return "'" + Value + "'";
            }

            if (Kind == LiteralKind.Null)
            {
                return "NULL";
            }

            return Value;
        }
    }

    // An aggregate function call: COUNT(id), SUM(age), COUNT(*) ...
    public class AggregateOperand : Operand
    {
        public string FunctionName { get; private set; }
        public ColumnOperand Argument { get; private set; }
        public bool IsStar { get; private set; }

        public AggregateOperand(string functionName, ColumnOperand argument, bool isStar, Token token)
        {
            FunctionName = functionName;
            Argument = argument;
            IsStar = isStar;
            Token = token;
        }

        public override string ToDisplay()
        {
            if (IsStar)
            {
                return FunctionName + "(*)";
            }

            return FunctionName + "(" + Argument.ToDisplay() + ")";
        }
    }

    // One item of a SELECT list: either * or a column / aggregate.
    public class SelectItem
    {
        public bool IsStar { get; private set; }
        public Operand Operand { get; private set; }

        public SelectItem(bool isStar, Operand operand)
        {
            IsStar = isStar;
            Operand = operand;
        }

        public string ToDisplay()
        {
            return IsStar ? "*" : Operand.ToDisplay();
        }
    }

    // One column = value pair of an UPDATE ... SET clause.
    public class Assignment
    {
        public ColumnOperand Column { get; private set; }
        public LiteralOperand Value { get; private set; }

        public Assignment(ColumnOperand column, LiteralOperand value)
        {
            Column = column;
            Value = value;
        }
    }

    // ----- Conditions (WHERE / HAVING) -----

    public abstract class Condition
    {
    }

    // condition AND condition   /   condition OR condition
    public class BinaryCondition : Condition
    {
        public Condition Left { get; private set; }
        public string Operator { get; private set; }
        public Condition Right { get; private set; }

        public BinaryCondition(Condition left, string op, Condition right)
        {
            Left = left;
            Operator = op;
            Right = right;
        }
    }

    // NOT condition
    public class NotCondition : Condition
    {
        public Condition Inner { get; private set; }

        public NotCondition(Condition inner)
        {
            Inner = inner;
        }
    }

    // operand comparison-operator operand, for example age >= 18
    public class ComparisonCondition : Condition
    {
        public Operand Left { get; private set; }
        public string Operator { get; private set; }
        public Operand Right { get; private set; }
        public Token OperatorToken { get; private set; }

        public ComparisonCondition(Operand left, string op, Operand right, Token operatorToken)
        {
            Left = left;
            Operator = op;
            Right = right;
            OperatorToken = operatorToken;
        }
    }

    // operand [NOT] LIKE pattern
    public class LikeCondition : Condition
    {
        public Operand Left { get; private set; }
        public bool IsNegated { get; private set; }
        public Operand Pattern { get; private set; }

        public LikeCondition(Operand left, bool isNegated, Operand pattern)
        {
            Left = left;
            IsNegated = isNegated;
            Pattern = pattern;
        }
    }

    // operand [NOT] IN (value, value, ...)
    public class InCondition : Condition
    {
        public Operand Left { get; private set; }
        public bool IsNegated { get; private set; }
        public List<LiteralOperand> Values { get; private set; }

        public InCondition(Operand left, bool isNegated, List<LiteralOperand> values)
        {
            Left = left;
            IsNegated = isNegated;
            Values = values;
        }
    }

    // operand [NOT] BETWEEN lower AND upper
    public class BetweenCondition : Condition
    {
        public Operand Left { get; private set; }
        public bool IsNegated { get; private set; }
        public LiteralOperand Lower { get; private set; }
        public LiteralOperand Upper { get; private set; }

        public BetweenCondition(Operand left, bool isNegated,
            LiteralOperand lower, LiteralOperand upper)
        {
            Left = left;
            IsNegated = isNegated;
            Lower = lower;
            Upper = upper;
        }
    }

    // operand IS [NOT] NULL
    public class IsNullCondition : Condition
    {
        public Operand Left { get; private set; }
        public bool IsNegated { get; private set; }

        public IsNullCondition(Operand left, bool isNegated)
        {
            Left = left;
            IsNegated = isNegated;
        }
    }

    // ----- Statements -----

    public abstract class SqlStatement
    {
        public string TableName { get; set; }
        public Token TableToken { get; set; }
        public string TableAlias { get; set; }
    }

    public class SelectStatement : SqlStatement
    {
        public bool Distinct { get; set; }
        public List<SelectItem> Items { get; set; }
        public Condition Where { get; set; }
        public List<ColumnOperand> GroupBy { get; set; }
        public Condition Having { get; set; }
        public ColumnOperand OrderBy { get; set; }
        public string OrderDirection { get; set; }

        public SelectStatement()
        {
            Items = new List<SelectItem>();
            GroupBy = new List<ColumnOperand>();
            OrderDirection = "ASC";
        }
    }

    public class InsertStatement : SqlStatement
    {
        public List<ColumnOperand> Columns { get; set; }
        public List<LiteralOperand> Values { get; set; }

        public InsertStatement()
        {
            Columns = new List<ColumnOperand>();
            Values = new List<LiteralOperand>();
        }
    }

    public class UpdateStatement : SqlStatement
    {
        public List<Assignment> Assignments { get; set; }
        public Condition Where { get; set; }

        public UpdateStatement()
        {
            Assignments = new List<Assignment>();
        }
    }

    public class DeleteStatement : SqlStatement
    {
        public Condition Where { get; set; }
    }
}
