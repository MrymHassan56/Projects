using System;
using System.Collections.Generic;
using SQLQueryParserValidator.Lexer;
using SQLQueryParserValidator.Models;

namespace SQLQueryParserValidator.Semantic
{
    // Phase 3: Semantic Analysis.
    // Checks the parsed query against the predefined schema in the symbol
    // table: referenced tables and columns must exist, compared/assigned
    // values must have compatible types, and the basic grouping/aggregate
    // rules must hold. All semantic errors found are reported together.
    public class SemanticAnalyzer
    {
        private enum ValueType
        {
            Numeric,
            String,
            Null,
            Unknown
        }

        private readonly SymbolTable symbolTable;
        private List<AnalysisError> errors;
        private TableSchema table;
        private string tableAlias;

        public SemanticAnalyzer(SymbolTable symbolTable)
        {
            this.symbolTable = symbolTable;
        }

        public List<AnalysisError> Analyze(SqlStatement statement)
        {
            errors = new List<AnalysisError>();
            tableAlias = statement.TableAlias;
            table = symbolTable.FindTable(statement.TableName);

            if (table == null)
            {
                AddError("Table '" + statement.TableName + "' does not exist in the " +
                         "predefined schema. Available tables: " +
                         symbolTable.TableNamesText() + ".",
                    statement.TableToken);
                return errors;
            }

            SelectStatement select = statement as SelectStatement;
            InsertStatement insert = statement as InsertStatement;
            UpdateStatement update = statement as UpdateStatement;
            DeleteStatement delete = statement as DeleteStatement;

            if (select != null)
            {
                AnalyzeSelect(select);
            }
            else if (insert != null)
            {
                AnalyzeInsert(insert);
            }
            else if (update != null)
            {
                AnalyzeUpdate(update);
            }
            else if (delete != null)
            {
                if (delete.Where != null)
                {
                    AnalyzeCondition(delete.Where, false, "WHERE");
                }
            }

            return errors;
        }

        // ----- Statement checks -----

        private void AnalyzeSelect(SelectStatement select)
        {
            bool hasAggregate = false;
            bool hasPlainColumn = false;
            bool hasStar = false;

            foreach (SelectItem item in select.Items)
            {
                if (item.IsStar)
                {
                    hasStar = true;
                }
                else
                {
                    if (item.Operand is AggregateOperand)
                    {
                        hasAggregate = true;
                    }
                    else
                    {
                        hasPlainColumn = true;
                    }

                    GetOperandType(item.Operand, true, "SELECT");
                }
            }

            if (select.Where != null)
            {
                AnalyzeCondition(select.Where, false, "WHERE");
            }

            foreach (ColumnOperand column in select.GroupBy)
            {
                ValidateColumn(column);
            }

            if (select.Having != null)
            {
                AnalyzeCondition(select.Having, true, "HAVING");
            }

            if (select.OrderBy != null)
            {
                ValidateColumn(select.OrderBy);
            }

            CheckGroupingRules(select, hasAggregate, hasPlainColumn, hasStar);
        }

        private void CheckGroupingRules(SelectStatement select, bool hasAggregate,
            bool hasPlainColumn, bool hasStar)
        {
            if (select.GroupBy.Count > 0)
            {
                if (hasStar)
                {
                    AddError("SELECT * cannot be used with GROUP BY. " +
                             "List the grouped columns explicitly.", null);
                }

                foreach (SelectItem item in select.Items)
                {
                    ColumnOperand column = item.Operand as ColumnOperand;
                    if (column != null && !IsInGroupBy(select, column))
                    {
                        AddError("Column '" + column.ColumnName + "' must either appear " +
                                 "in the GROUP BY clause or be used inside an aggregate function.",
                            column.Token);
                    }
                }

                if (select.Having != null)
                {
                    List<ColumnOperand> havingColumns = new List<ColumnOperand>();
                    CollectPlainColumns(select.Having, havingColumns);
                    foreach (ColumnOperand column in havingColumns)
                    {
                        if (!IsInGroupBy(select, column))
                        {
                            AddError("Column '" + column.ColumnName + "' in HAVING must " +
                                     "appear in the GROUP BY clause or be used inside " +
                                     "an aggregate function.", column.Token);
                        }
                    }
                }
            }
            else
            {
                if (hasAggregate && hasPlainColumn)
                {
                    AddError("Aggregate functions cannot be mixed with plain columns " +
                             "without a GROUP BY clause.", null);
                }

                if (select.Having != null)
                {
                    List<ColumnOperand> havingColumns = new List<ColumnOperand>();
                    CollectPlainColumns(select.Having, havingColumns);
                    if (havingColumns.Count > 0)
                    {
                        AddError("HAVING without GROUP BY can only test aggregate " +
                                 "functions. Use WHERE to filter plain columns.",
                            havingColumns[0].Token);
                    }
                }
            }
        }

        private bool IsInGroupBy(SelectStatement select, ColumnOperand column)
        {
            foreach (ColumnOperand grouped in select.GroupBy)
            {
                if (string.Equals(grouped.ColumnName, column.ColumnName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private void AnalyzeInsert(InsertStatement insert)
        {
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (ColumnOperand column in insert.Columns)
            {
                ValidateColumn(column);
                if (!seen.Add(column.ColumnName))
                {
                    AddError("Column '" + column.ColumnName +
                             "' is listed more than once in the INSERT column list.",
                        column.Token);
                }
            }

            if (insert.Columns.Count != insert.Values.Count)
            {
                AddError("The INSERT column list has " + insert.Columns.Count +
                         " column(s) but the VALUES list has " + insert.Values.Count +
                         " value(s). Both counts must match.", null);
                return;
            }

            for (int i = 0; i < insert.Columns.Count; i++)
            {
                CheckValueType(insert.Columns[i], insert.Values[i]);
            }
        }

        private void AnalyzeUpdate(UpdateStatement update)
        {
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (Assignment assignment in update.Assignments)
            {
                ValidateColumn(assignment.Column);
                if (!seen.Add(assignment.Column.ColumnName))
                {
                    AddError("Column '" + assignment.Column.ColumnName +
                             "' is assigned more than once in the SET clause.",
                        assignment.Column.Token);
                }

                CheckValueType(assignment.Column, assignment.Value);
            }

            if (update.Where != null)
            {
                AnalyzeCondition(update.Where, false, "WHERE");
            }
        }

        // ----- Condition checks -----

        private void AnalyzeCondition(Condition condition, bool allowAggregate, string clause)
        {
            BinaryCondition binary = condition as BinaryCondition;
            NotCondition not = condition as NotCondition;
            ComparisonCondition comparison = condition as ComparisonCondition;
            LikeCondition like = condition as LikeCondition;
            InCondition inCondition = condition as InCondition;
            BetweenCondition between = condition as BetweenCondition;
            IsNullCondition isNull = condition as IsNullCondition;

            if (binary != null)
            {
                AnalyzeCondition(binary.Left, allowAggregate, clause);
                AnalyzeCondition(binary.Right, allowAggregate, clause);
            }
            else if (not != null)
            {
                AnalyzeCondition(not.Inner, allowAggregate, clause);
            }
            else if (comparison != null)
            {
                ValueType leftType = GetOperandType(comparison.Left, allowAggregate, clause);
                ValueType rightType = GetOperandType(comparison.Right, allowAggregate, clause);
                CheckComparable(comparison.Left, leftType, comparison.Right, rightType,
                    comparison.OperatorToken);
            }
            else if (like != null)
            {
                ValueType leftType = GetOperandType(like.Left, allowAggregate, clause);
                ValueType patternType = GetOperandType(like.Pattern, allowAggregate, clause);

                if (leftType != ValueType.Unknown && leftType != ValueType.String)
                {
                    AddError("LIKE can only be used with a string column, but '" +
                             like.Left.ToDisplay() + "' is numeric.", like.Left.Token);
                }

                if (patternType != ValueType.Unknown && patternType != ValueType.String)
                {
                    AddError("The LIKE pattern must be a string, for example 'A%'.",
                        like.Pattern.Token);
                }
            }
            else if (inCondition != null)
            {
                ValueType leftType = GetOperandType(inCondition.Left, allowAggregate, clause);
                foreach (LiteralOperand value in inCondition.Values)
                {
                    ValueType valueType = GetLiteralType(value);
                    if (leftType != ValueType.Unknown && valueType != ValueType.Null &&
                        leftType != valueType)
                    {
                        AddError("Value " + value.ToDisplay() + " in the IN list does not " +
                                 "match the type of '" + inCondition.Left.ToDisplay() + "'.",
                            value.Token);
                    }
                }
            }
            else if (between != null)
            {
                ValueType leftType = GetOperandType(between.Left, allowAggregate, clause);
                CheckBetweenBound(between.Left, leftType, between.Lower);
                CheckBetweenBound(between.Left, leftType, between.Upper);
            }
            else if (isNull != null)
            {
                GetOperandType(isNull.Left, allowAggregate, clause);
            }
        }

        private void CheckBetweenBound(Operand left, ValueType leftType, LiteralOperand bound)
        {
            ValueType boundType = GetLiteralType(bound);
            if (leftType != ValueType.Unknown && boundType != ValueType.Null &&
                leftType != boundType)
            {
                AddError("BETWEEN bound " + bound.ToDisplay() + " does not match the " +
                         "type of '" + left.ToDisplay() + "'.", bound.Token);
            }
        }

        private void CheckComparable(Operand left, ValueType leftType,
            Operand right, ValueType rightType, Token operatorToken)
        {
            if (leftType == ValueType.Unknown || rightType == ValueType.Unknown ||
                leftType == ValueType.Null || rightType == ValueType.Null)
            {
                return;
            }

            if (leftType != rightType)
            {
                AddError("Cannot compare " + DescribeType(leftType) + " '" +
                         left.ToDisplay() + "' with " + DescribeType(rightType) + " '" +
                         right.ToDisplay() + "'.", operatorToken);
            }
        }

        // ----- Operand / column checks -----

        // Validates an operand and returns its type.
        private ValueType GetOperandType(Operand operand, bool allowAggregate, string clause)
        {
            ColumnOperand column = operand as ColumnOperand;
            LiteralOperand literal = operand as LiteralOperand;
            AggregateOperand aggregate = operand as AggregateOperand;

            if (column != null)
            {
                ColumnSchema schema = ValidateColumn(column);
                if (schema == null)
                {
                    return ValueType.Unknown;
                }

                return schema.Type == ColumnType.Numeric
                    ? ValueType.Numeric
                    : ValueType.String;
            }

            if (literal != null)
            {
                return GetLiteralType(literal);
            }

            if (aggregate != null)
            {
                return GetAggregateType(aggregate, allowAggregate, clause);
            }

            return ValueType.Unknown;
        }

        private ValueType GetAggregateType(AggregateOperand aggregate,
            bool allowAggregate, string clause)
        {
            if (!allowAggregate)
            {
                AddError("Aggregate function " + aggregate.FunctionName +
                         " cannot be used in the " + clause + " clause. " +
                         "Aggregates belong in SELECT or HAVING.", aggregate.Token);
            }

            if (aggregate.IsStar)
            {
                if (aggregate.FunctionName != "COUNT")
                {
                    AddError("Only COUNT can be used with *. " + aggregate.FunctionName +
                             " needs a column name, for example " + aggregate.FunctionName +
                             "(age).", aggregate.Token);
                }

                return ValueType.Numeric;
            }

            ColumnSchema argumentSchema = ValidateColumn(aggregate.Argument);
            if (argumentSchema == null)
            {
                return ValueType.Unknown;
            }

            if ((aggregate.FunctionName == "SUM" || aggregate.FunctionName == "AVG") &&
                argumentSchema.Type != ColumnType.Numeric)
            {
                AddError(aggregate.FunctionName + " can only be used with a numeric " +
                         "column, but '" + aggregate.Argument.ColumnName + "' is a string column.",
                    aggregate.Token);
            }

            if (aggregate.FunctionName == "COUNT" ||
                aggregate.FunctionName == "SUM" ||
                aggregate.FunctionName == "AVG")
            {
                return ValueType.Numeric;
            }

            // MIN / MAX return the type of their argument.
            return argumentSchema.Type == ColumnType.Numeric
                ? ValueType.Numeric
                : ValueType.String;
        }

        private ValueType GetLiteralType(LiteralOperand literal)
        {
            if (literal.Kind == LiteralKind.Number)
            {
                return ValueType.Numeric;
            }

            if (literal.Kind == LiteralKind.String)
            {
                return ValueType.String;
            }

            return ValueType.Null;
        }

        // Checks that a column exists in the table (and that a qualifier,
        // if written, matches the table name or its alias).
        private ColumnSchema ValidateColumn(ColumnOperand column)
        {
            if (!string.IsNullOrEmpty(column.Qualifier) &&
                !string.Equals(column.Qualifier, table.Name, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(column.Qualifier, tableAlias, StringComparison.OrdinalIgnoreCase))
            {
                AddError("Unknown table or alias '" + column.Qualifier + "' before column '" +
                         column.ColumnName + "'. The query uses table '" + table.Name + "'" +
                         (string.IsNullOrEmpty(tableAlias)
                             ? "."
                             : " with alias '" + tableAlias + "'."),
                    column.Token);
                return null;
            }

            ColumnSchema schema = table.FindColumn(column.ColumnName);
            if (schema == null)
            {
                AddError("Column '" + column.ColumnName + "' does not exist in table '" +
                         table.Name + "'. Available columns: " +
                         table.ColumnNamesText() + ".", column.Token);
            }

            return schema;
        }

        private void CheckValueType(ColumnOperand column, LiteralOperand value)
        {
            ColumnSchema schema = table.FindColumn(column.ColumnName);
            if (schema == null)
            {
                return; // already reported by ValidateColumn
            }

            ValueType valueType = GetLiteralType(value);
            if (valueType == ValueType.Null)
            {
                return;
            }

            ValueType columnType = schema.Type == ColumnType.Numeric
                ? ValueType.Numeric
                : ValueType.String;

            if (valueType != columnType)
            {
                AddError("Value " + value.ToDisplay() + " does not match column '" +
                         column.ColumnName + "', which is a " +
                         (schema.Type == ColumnType.Numeric ? "numeric" : "string") +
                         " column.", value.Token);
            }
        }

        // Collects plain (non-aggregate) columns used in a condition.
        private void CollectPlainColumns(Condition condition, List<ColumnOperand> result)
        {
            BinaryCondition binary = condition as BinaryCondition;
            NotCondition not = condition as NotCondition;
            ComparisonCondition comparison = condition as ComparisonCondition;
            LikeCondition like = condition as LikeCondition;
            InCondition inCondition = condition as InCondition;
            BetweenCondition between = condition as BetweenCondition;
            IsNullCondition isNull = condition as IsNullCondition;

            if (binary != null)
            {
                CollectPlainColumns(binary.Left, result);
                CollectPlainColumns(binary.Right, result);
            }
            else if (not != null)
            {
                CollectPlainColumns(not.Inner, result);
            }
            else if (comparison != null)
            {
                AddPlainColumn(comparison.Left, result);
                AddPlainColumn(comparison.Right, result);
            }
            else if (like != null)
            {
                AddPlainColumn(like.Left, result);
                AddPlainColumn(like.Pattern, result);
            }
            else if (inCondition != null)
            {
                AddPlainColumn(inCondition.Left, result);
            }
            else if (between != null)
            {
                AddPlainColumn(between.Left, result);
            }
            else if (isNull != null)
            {
                AddPlainColumn(isNull.Left, result);
            }
        }

        private void AddPlainColumn(Operand operand, List<ColumnOperand> result)
        {
            ColumnOperand column = operand as ColumnOperand;
            if (column != null)
            {
                result.Add(column);
            }
        }

        private string DescribeType(ValueType type)
        {
            return type == ValueType.Numeric ? "numeric" : "string";
        }

        private void AddError(string message, Token token)
        {
            int line = token != null ? token.Line : 0;
            int column = token != null ? token.Column : 0;
            errors.Add(new AnalysisError("Semantic", message, line, column));
        }
    }
}
