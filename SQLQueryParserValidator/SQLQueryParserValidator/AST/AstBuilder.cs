using SQLQueryParserValidator.Models;

namespace SQLQueryParserValidator.AST
{
    // Phase: AST Generation.
    // Builds an Abstract Syntax Tree from the parsed statement: statement
    // type, columns, table, conditions, grouping, sorting and aggregates.
    public class AstBuilder
    {
        public AstNode Build(SqlStatement statement)
        {
            SelectStatement select = statement as SelectStatement;
            InsertStatement insert = statement as InsertStatement;
            UpdateStatement update = statement as UpdateStatement;
            DeleteStatement delete = statement as DeleteStatement;

            if (select != null)
            {
                return BuildSelect(select);
            }

            if (insert != null)
            {
                return BuildInsert(insert);
            }

            if (update != null)
            {
                return BuildUpdate(update);
            }

            return BuildDelete(delete);
        }

        private AstNode BuildSelect(SelectStatement select)
        {
            AstNode root = new AstNode("SELECT Statement");
            root.Add("Distinct: " + (select.Distinct ? "Yes" : "No"));

            AstNode selectList = root.Add("Select List");
            foreach (SelectItem item in select.Items)
            {
                if (item.IsStar)
                {
                    selectList.Add("* (all columns)");
                }
                else
                {
                    selectList.Add(BuildOperand(item.Operand));
                }
            }

            AddTable(root, select, "From");

            if (select.Where != null)
            {
                AstNode where = root.Add("Where");
                where.Add(BuildCondition(select.Where));
            }

            if (select.GroupBy.Count > 0)
            {
                AstNode groupBy = root.Add("Group By");
                foreach (ColumnOperand column in select.GroupBy)
                {
                    groupBy.Add(column.ToDisplay());
                }
            }

            if (select.Having != null)
            {
                AstNode having = root.Add("Having");
                having.Add(BuildCondition(select.Having));
            }

            if (select.OrderBy != null)
            {
                AstNode orderBy = root.Add("Order By");
                orderBy.Add(select.OrderBy.ToDisplay());
                orderBy.Add("Direction: " + select.OrderDirection);
            }

            return root;
        }

        private AstNode BuildInsert(InsertStatement insert)
        {
            AstNode root = new AstNode("INSERT Statement");
            AddTable(root, insert, "Into Table");

            AstNode columns = root.Add("Columns");
            foreach (ColumnOperand column in insert.Columns)
            {
                columns.Add(column.ToDisplay());
            }

            AstNode values = root.Add("Values");
            foreach (LiteralOperand value in insert.Values)
            {
                values.Add(value.ToDisplay());
            }

            return root;
        }

        private AstNode BuildUpdate(UpdateStatement update)
        {
            AstNode root = new AstNode("UPDATE Statement");
            AddTable(root, update, "Table");

            AstNode assignments = root.Add("Assignments (SET)");
            foreach (Assignment assignment in update.Assignments)
            {
                AstNode node = assignments.Add("=");
                node.Add(assignment.Column.ToDisplay());
                node.Add(assignment.Value.ToDisplay());
            }

            if (update.Where != null)
            {
                AstNode where = root.Add("Where");
                where.Add(BuildCondition(update.Where));
            }

            return root;
        }

        private AstNode BuildDelete(DeleteStatement delete)
        {
            AstNode root = new AstNode("DELETE Statement");
            AddTable(root, delete, "From Table");

            if (delete.Where != null)
            {
                AstNode where = root.Add("Where");
                where.Add(BuildCondition(delete.Where));
            }

            return root;
        }

        private void AddTable(AstNode root, SqlStatement statement, string label)
        {
            AstNode tableNode = root.Add(label);
            tableNode.Add(statement.TableName);
            if (!string.IsNullOrEmpty(statement.TableAlias))
            {
                tableNode.Add("Alias: " + statement.TableAlias);
            }
        }

        private AstNode BuildCondition(Condition condition)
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
                AstNode node = new AstNode(binary.Operator);
                node.Add(BuildCondition(binary.Left));
                node.Add(BuildCondition(binary.Right));
                return node;
            }

            if (not != null)
            {
                AstNode node = new AstNode("NOT");
                node.Add(BuildCondition(not.Inner));
                return node;
            }

            if (comparison != null)
            {
                AstNode node = new AstNode(comparison.Operator);
                node.Add(BuildOperand(comparison.Left));
                node.Add(BuildOperand(comparison.Right));
                return node;
            }

            if (like != null)
            {
                AstNode node = new AstNode(like.IsNegated ? "NOT LIKE" : "LIKE");
                node.Add(BuildOperand(like.Left));
                node.Add(BuildOperand(like.Pattern));
                return node;
            }

            if (inCondition != null)
            {
                AstNode node = new AstNode(inCondition.IsNegated ? "NOT IN" : "IN");
                node.Add(BuildOperand(inCondition.Left));
                AstNode values = node.Add("Values");
                foreach (LiteralOperand value in inCondition.Values)
                {
                    values.Add(value.ToDisplay());
                }

                return node;
            }

            if (between != null)
            {
                AstNode node = new AstNode(between.IsNegated ? "NOT BETWEEN" : "BETWEEN");
                node.Add(BuildOperand(between.Left));
                node.Add("Lower: " + between.Lower.ToDisplay());
                node.Add("Upper: " + between.Upper.ToDisplay());
                return node;
            }

            AstNode isNullNode = new AstNode(isNull.IsNegated ? "IS NOT NULL" : "IS NULL");
            isNullNode.Add(BuildOperand(isNull.Left));
            return isNullNode;
        }

        private AstNode BuildOperand(Operand operand)
        {
            AggregateOperand aggregate = operand as AggregateOperand;
            if (aggregate != null)
            {
                AstNode node = new AstNode("Aggregate: " + aggregate.FunctionName);
                node.Add(aggregate.IsStar ? "*" : aggregate.Argument.ToDisplay());
                return node;
            }

            return new AstNode(operand.ToDisplay());
        }
    }
}
