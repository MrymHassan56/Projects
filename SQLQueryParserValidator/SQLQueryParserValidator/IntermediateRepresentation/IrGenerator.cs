using System.Collections.Generic;
using System.Text;
using SQLQueryParserValidator.Models;

namespace SQLQueryParserValidator.IntermediateRepresentation
{
    // Phase: Intermediate Representation (IR) Generation.
    // Creates a readable, AST-based summary of a successfully analyzed
    // query. The IR only describes the query; it never executes SQL.
    public class IrGenerator
    {
        public string Generate(SqlStatement statement)
        {
            SelectStatement select = statement as SelectStatement;
            InsertStatement insert = statement as InsertStatement;
            UpdateStatement update = statement as UpdateStatement;
            DeleteStatement delete = statement as DeleteStatement;

            if (select != null)
            {
                return GenerateSelect(select);
            }

            if (insert != null)
            {
                return GenerateInsert(insert);
            }

            if (update != null)
            {
                return GenerateUpdate(update);
            }

            return GenerateDelete(delete);
        }

        private string GenerateSelect(SelectStatement select)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Operation: SELECT");
            builder.AppendLine("Source Table: " + TableText(select));
            builder.AppendLine("Distinct: " + (select.Distinct ? "Yes" : "No"));

            List<string> columns = new List<string>();
            foreach (SelectItem item in select.Items)
            {
                columns.Add(item.ToDisplay());
            }

            builder.AppendLine("Selected Columns: " +
                string.Join(", ", columns.ToArray()));

            if (select.Where != null)
            {
                builder.AppendLine("Filter (WHERE): " + ConditionText(select.Where));
            }

            if (select.GroupBy.Count > 0)
            {
                List<string> groupColumns = new List<string>();
                foreach (ColumnOperand column in select.GroupBy)
                {
                    groupColumns.Add(column.ToDisplay());
                }

                builder.AppendLine("Grouping (GROUP BY): " +
                    string.Join(", ", groupColumns.ToArray()));
            }

            if (select.Having != null)
            {
                builder.AppendLine("Group Filter (HAVING): " +
                    ConditionText(select.Having));
            }

            if (select.OrderBy != null)
            {
                builder.AppendLine("Sorting (ORDER BY): " +
                    select.OrderBy.ToDisplay() + " " + select.OrderDirection);
            }

            return builder.ToString().TrimEnd();
        }

        private string GenerateInsert(InsertStatement insert)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Operation: INSERT");
            builder.AppendLine("Target Table: " + insert.TableName);

            List<string> columns = new List<string>();
            foreach (ColumnOperand column in insert.Columns)
            {
                columns.Add(column.ToDisplay());
            }

            List<string> values = new List<string>();
            foreach (LiteralOperand value in insert.Values)
            {
                values.Add(value.ToDisplay());
            }

            builder.AppendLine("Columns: " + string.Join(", ", columns.ToArray()));
            builder.AppendLine("Inserted Values: " + string.Join(", ", values.ToArray()));
            return builder.ToString().TrimEnd();
        }

        private string GenerateUpdate(UpdateStatement update)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Operation: UPDATE");
            builder.AppendLine("Target Table: " + update.TableName);

            builder.AppendLine("Updated Assignments:");
            foreach (Assignment assignment in update.Assignments)
            {
                builder.AppendLine("  " + assignment.Column.ToDisplay() +
                    " = " + assignment.Value.ToDisplay());
            }

            if (update.Where != null)
            {
                builder.AppendLine("Filter (WHERE): " + ConditionText(update.Where));
            }
            else
            {
                builder.AppendLine("Filter (WHERE): none (all rows)");
            }

            return builder.ToString().TrimEnd();
        }

        private string GenerateDelete(DeleteStatement delete)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Operation: DELETE");
            builder.AppendLine("Target Table: " + delete.TableName);

            if (delete.Where != null)
            {
                builder.AppendLine("Deletion Criteria (WHERE): " +
                    ConditionText(delete.Where));
            }
            else
            {
                builder.AppendLine("Deletion Criteria (WHERE): none (all rows)");
            }

            return builder.ToString().TrimEnd();
        }

        private string TableText(SqlStatement statement)
        {
            if (string.IsNullOrEmpty(statement.TableAlias))
            {
                return statement.TableName;
            }

            return statement.TableName + " AS " + statement.TableAlias;
        }

        // Rebuilds a readable condition text from the condition tree.
        public string ConditionText(Condition condition)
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
                return "(" + ConditionText(binary.Left) + " " + binary.Operator +
                       " " + ConditionText(binary.Right) + ")";
            }

            if (not != null)
            {
                return "NOT " + ConditionText(not.Inner);
            }

            if (comparison != null)
            {
                return comparison.Left.ToDisplay() + " " + comparison.Operator +
                       " " + comparison.Right.ToDisplay();
            }

            if (like != null)
            {
                return like.Left.ToDisplay() +
                       (like.IsNegated ? " NOT LIKE " : " LIKE ") +
                       like.Pattern.ToDisplay();
            }

            if (inCondition != null)
            {
                List<string> values = new List<string>();
                foreach (LiteralOperand value in inCondition.Values)
                {
                    values.Add(value.ToDisplay());
                }

                return inCondition.Left.ToDisplay() +
                       (inCondition.IsNegated ? " NOT IN (" : " IN (") +
                       string.Join(", ", values.ToArray()) + ")";
            }

            if (between != null)
            {
                return between.Left.ToDisplay() +
                       (between.IsNegated ? " NOT BETWEEN " : " BETWEEN ") +
                       between.Lower.ToDisplay() + " AND " +
                       between.Upper.ToDisplay();
            }

            return isNull.Left.ToDisplay() +
                   (isNull.IsNegated ? " IS NOT NULL" : " IS NULL");
        }
    }
}
