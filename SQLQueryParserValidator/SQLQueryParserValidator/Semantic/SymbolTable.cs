using System;
using System.Collections.Generic;
using System.Text;

namespace SQLQueryParserValidator.Semantic
{
    public enum ColumnType
    {
        Numeric,
        String
    }

    // One column of a predefined table, with its data type.
    public class ColumnSchema
    {
        public string Name { get; private set; }
        public ColumnType Type { get; private set; }

        public ColumnSchema(string name, ColumnType type)
        {
            Name = name;
            Type = type;
        }
    }

    // One predefined table and its columns.
    public class TableSchema
    {
        public string Name { get; private set; }
        public List<ColumnSchema> Columns { get; private set; }
        private readonly Dictionary<string, ColumnSchema> columnsByName;

        public TableSchema(string name)
        {
            Name = name;
            Columns = new List<ColumnSchema>();
            columnsByName = new Dictionary<string, ColumnSchema>(
                StringComparer.OrdinalIgnoreCase);
        }

        public void AddColumn(string name, ColumnType type)
        {
            ColumnSchema column = new ColumnSchema(name, type);
            Columns.Add(column);
            columnsByName[name] = column;
        }

        public ColumnSchema FindColumn(string name)
        {
            ColumnSchema column;
            if (columnsByName.TryGetValue(name, out column))
            {
                return column;
            }

            return null;
        }

        public string ColumnNamesText()
        {
            List<string> names = new List<string>();
            foreach (ColumnSchema column in Columns)
            {
                names.Add(column.Name);
            }

            return string.Join(", ", names.ToArray());
        }
    }

    // The symbol table: the predefined schema stored in C# dictionaries.
    // Semantic analysis checks every table and column reference against it.
    // The application never connects to a real database.
    public class SymbolTable
    {
        private readonly Dictionary<string, TableSchema> tables;

        public SymbolTable()
        {
            tables = new Dictionary<string, TableSchema>(
                StringComparer.OrdinalIgnoreCase);

            TableSchema students = new TableSchema("Students");
            students.AddColumn("id", ColumnType.Numeric);
            students.AddColumn("name", ColumnType.String);
            students.AddColumn("age", ColumnType.Numeric);
            tables.Add(students.Name, students);

            TableSchema teachers = new TableSchema("Teachers");
            teachers.AddColumn("id", ColumnType.Numeric);
            teachers.AddColumn("name", ColumnType.String);
            teachers.AddColumn("subject", ColumnType.String);
            tables.Add(teachers.Name, teachers);

            TableSchema courses = new TableSchema("Courses");
            courses.AddColumn("id", ColumnType.Numeric);
            courses.AddColumn("title", ColumnType.String);
            courses.AddColumn("credits", ColumnType.Numeric);
            tables.Add(courses.Name, courses);
        }

        public TableSchema FindTable(string name)
        {
            TableSchema table;
            if (name != null && tables.TryGetValue(name, out table))
            {
                return table;
            }

            return null;
        }

        // All predefined tables, sorted by name, for display in the
        // Symbol Table tab of the interface.
        public List<TableSchema> AllTables()
        {
            List<TableSchema> result = new List<TableSchema>(tables.Values);
            result.Sort(delegate (TableSchema a, TableSchema b)
            {
                return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            });
            return result;
        }

        public string TableNamesText()
        {
            List<string> names = new List<string>();
            foreach (TableSchema table in tables.Values)
            {
                names.Add(table.Name);
            }

            names.Sort();
            return string.Join(", ", names.ToArray());
        }

        // Text shown in the interface so the user knows the valid schema.
        public string SchemaDisplayText()
        {
            StringBuilder builder = new StringBuilder();
            List<string> names = new List<string>(tables.Keys);
            names.Sort();

            foreach (string name in names)
            {
                TableSchema table = tables[name];
                List<string> columns = new List<string>();
                foreach (ColumnSchema column in table.Columns)
                {
                    columns.Add(column.Name + " (" +
                        (column.Type == ColumnType.Numeric ? "numeric" : "string") + ")");
                }

                builder.AppendLine(table.Name + ": " +
                    string.Join(", ", columns.ToArray()));
            }

            return builder.ToString().TrimEnd();
        }
    }
}
