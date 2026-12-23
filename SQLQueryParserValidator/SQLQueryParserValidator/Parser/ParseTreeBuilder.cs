using SQLQueryParserValidator.AST;
using SQLQueryParserValidator.Models;

namespace SQLQueryParserValidator.Parser
{
    // Builds the Parse Tree (concrete syntax tree) of Phase 2.
    // Unlike the AST, the parse tree keeps the grammar structure and the
    // keywords of the query, so it shows exactly how the Recursive Descent
    // Parser matched the query against the grammar rules.
    public class ParseTreeBuilder
    {
        public AstNode Build(SqlStatement statement)
        {
            AstNode root = new AstNode("Query");

            SelectStatement select = statement as SelectStatement;
            InsertStatement insert = statement as InsertStatement;
            UpdateStatement update = statement as UpdateStatement;
            DeleteStatement delete = statement as DeleteStatement;

            if (select != null)
            {
                root.Add(BuildSelect(select));
            }
            else if (insert != null)
            {
                root.Add(BuildInsert(insert));
            }
            else if (update != null)
            {
                root.Add(BuildUpdate(update));
            }
            else if (delete != null)
            {
                root.Add(BuildDelete(delete));
            }

            root.Add(";");
            return root;
        }

        private AstNode BuildSelect(SelectStatement select)
        {
            AstNode node = new AstNode("SelectStatement");
            node.Add("SELECT");

            if (select.Distinct)
            {
                node.Add("DISTINCT");
            }

            AstNode selectList = node.Add("SelectList");
            for (int i = 0; i < select.Items.Count; i++)
            {
                if (i > 0)
                {
                    selectList.Add(",");
                }

                SelectItem item = select.Items[i];
                if (item.IsStar)
                {
                    selectList.Add("*");
                }
                else
                {
                    selectList.Add(BuildOperand(item.Operand));
                }
            }

            AstNode fromClause = node.Add("FromClause");
            fromClause.Add("FROM");
            fromClause.Add("TableName: " + select.TableName);
            if (!string.IsNullOrEmpty(select.TableAlias))
            {
                fromClause.Add("AS");
                fromClause.Add("Alias: " + select.TableAlias);
            }

            if (select.Where != null)
            {
                AstNode whereClause = node.Add("WhereClause");
                whereClause.Add("WHERE");
                whereClause.Add(BuildCondition(select.Where));
            }

            if (select.GroupBy.Count > 0)
            {
                AstNode groupByClause = node.Add("GroupByClause");
                groupByClause.Add("GROUP");
                groupByClause.Add("BY");
                AstNode columnList = groupByClause.Add("ColumnList");
                for (int i = 0; i < select.GroupBy.Count; i++)
                {
                    if (i > 0)
                    {
                        columnList.Add(",");
                    }

                    columnList.Add("Column: " + select.GroupBy[i].ToDisplay());
                }
            }

            if (select.Having != null)
            {
                AstNode havingClause = node.Add("HavingClause");
                havingClause.Add("HAVING");
                havingClause.Add(BuildCondition(select.Having));
            }

            if (select.OrderBy != null)
            {
                AstNode orderByClause = node.Add("OrderByClause");
                orderByClause.Add("ORDER");
                orderByClause.Add("BY");
                orderByClause.Add("Column: " + select.OrderBy.ToDisplay());
                orderByClause.Add(select.OrderDirection);
            }

            return node;
        }

        private AstNode BuildInsert(InsertStatement insert)
        {
            AstNode node = new AstNode("InsertStatement");
            node.Add("INSERT");
            node.Add("INTO");
            node.Add("TableName: " + insert.TableName);
            node.Add("(");

            AstNode columnList = node.Add("ColumnList");
            for (int i = 0; i < insert.Columns.Count; i++)
            {
                if (i > 0)
                {
                    columnList.Add(",");
                }

                columnList.Add("Column: " + insert.Columns[i].ToDisplay());
            }

            node.Add(")");
            node.Add("VALUES");
            node.Add("(");

            AstNode valueList = node.Add("ValueList");
            for (int i = 0; i < insert.Values.Count; i++)
            {
                if (i > 0)
                {
                    valueList.Add(",");
                }

                valueList.Add("Value: " + insert.Values[i].ToDisplay());
            }

            node.Add(")");
            return node;
        }

        private AstNode BuildUpdate(UpdateStatement update)
        {
            AstNode node = new AstNode("UpdateStatement");
            node.Add("UPDATE");
            node.Add("TableName: " + update.TableName);
            node.Add("SET");

            AstNode assignmentList = node.Add("AssignmentList");
            for (int i = 0; i < update.Assignments.Count; i++)
            {
                if (i > 0)
                {
                    assignmentList.Add(",");
                }

                AstNode assignment = assignmentList.Add("Assignment");
                assignment.Add("Column: " + update.Assignments[i].Column.ToDisplay());
                assignment.Add("=");
                assignment.Add("Value: " + update.Assignments[i].Value.ToDisplay());
            }

            if (update.Where != null)
            {
                AstNode whereClause = node.Add("WhereClause");
                whereClause.Add("WHERE");
                whereClause.Add(BuildCondition(update.Where));
            }

            return node;
        }

        private AstNode BuildDelete(DeleteStatement delete)
        {
            AstNode node = new AstNode("DeleteStatement");
            node.Add("DELETE");
            node.Add("FROM");
            node.Add("TableName: " + delete.TableName);

            if (delete.Where != null)
            {
                AstNode whereClause = node.Add("WhereClause");
                whereClause.Add("WHERE");
                whereClause.Add(BuildCondition(delete.Where));
            }

            return node;
        }

        private AstNode BuildCondition(Condition condition)
        {
            AstNode node = new AstNode("Condition");

            BinaryCondition binary = condition as BinaryCondition;
            NotCondition not = condition as NotCondition;

            if (binary != null)
            {
                AstNode binaryNode = node.Add(
                    binary.Operator == "OR" ? "OrCondition" : "AndCondition");
                binaryNode.Add(BuildCondition(binary.Left));
                binaryNode.Add(binary.Operator);
                binaryNode.Add(BuildCondition(binary.Right));
                return node;
            }

            if (not != null)
            {
                AstNode notNode = node.Add("NotCondition");
                notNode.Add("NOT");
                notNode.Add(BuildCondition(not.Inner));
                return node;
            }

            node.Add(BuildPredicate(condition));
            return node;
        }

        private AstNode BuildPredicate(Condition condition)
        {
            AstNode node = new AstNode("Predicate");

            ComparisonCondition comparison = condition as ComparisonCondition;
            LikeCondition like = condition as LikeCondition;
            InCondition inCondition = condition as InCondition;
            BetweenCondition between = condition as BetweenCondition;
            IsNullCondition isNull = condition as IsNullCondition;

            if (comparison != null)
            {
                node.Add(BuildOperand(comparison.Left));
                node.Add("ComparisonOperator: " + comparison.Operator);
                node.Add(BuildOperand(comparison.Right));
            }
            else if (like != null)
            {
                node.Add(BuildOperand(like.Left));
                if (like.IsNegated)
                {
                    node.Add("NOT");
                }

                node.Add("LIKE");
                node.Add(BuildOperand(like.Pattern));
            }
            else if (inCondition != null)
            {
                node.Add(BuildOperand(inCondition.Left));
                if (inCondition.IsNegated)
                {
                    node.Add("NOT");
                }

                node.Add("IN");
                node.Add("(");
                AstNode valueList = node.Add("ValueList");
                for (int i = 0; i < inCondition.Values.Count; i++)
                {
                    if (i > 0)
                    {
                        valueList.Add(",");
                    }

                    valueList.Add("Value: " + inCondition.Values[i].ToDisplay());
                }

                node.Add(")");
            }
            else if (between != null)
            {
                node.Add(BuildOperand(between.Left));
                if (between.IsNegated)
                {
                    node.Add("NOT");
                }

                node.Add("BETWEEN");
                node.Add("Value: " + between.Lower.ToDisplay());
                node.Add("AND");
                node.Add("Value: " + between.Upper.ToDisplay());
            }
            else if (isNull != null)
            {
                node.Add(BuildOperand(isNull.Left));
                node.Add("IS");
                if (isNull.IsNegated)
                {
                    node.Add("NOT");
                }

                node.Add("NULL");
            }

            return node;
        }

        private AstNode BuildOperand(Operand operand)
        {
            AstNode node = new AstNode("Operand");

            ColumnOperand column = operand as ColumnOperand;
            LiteralOperand literal = operand as LiteralOperand;
            AggregateOperand aggregate = operand as AggregateOperand;

            if (column != null)
            {
                node.Add("Column: " + column.ToDisplay());
            }
            else if (literal != null)
            {
                node.Add("Literal: " + literal.ToDisplay());
            }
            else if (aggregate != null)
            {
                AstNode function = node.Add("AggregateFunction: " +
                    aggregate.FunctionName);
                function.Add("(");
                function.Add(aggregate.IsStar
                    ? "*"
                    : "Column: " + aggregate.Argument.ToDisplay());
                function.Add(")");
            }

            return node;
        }
    }
}
